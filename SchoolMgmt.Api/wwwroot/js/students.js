document.addEventListener('DOMContentLoaded', () => {
    loadStudents();
    document.getElementById('create-student-form').addEventListener('submit', handleCreateStudent);
    document.getElementById('assign-grade-form').addEventListener('submit', handleAssignGrade);
    document.getElementById('edit-student-form').addEventListener('submit', handleUpdateStudent);
});

// Edit Student Logic
function openEditStudentModal(student) {
    document.getElementById('edit-student-id').value = student.id;
    document.getElementById('edit-name').value = student.name;
    document.getElementById('edit-grade').value = student.grade;
    document.getElementById('edit-isFeesPaid').value = student.isFeesPaid.toString();
    document.getElementById('edit-student-modal').classList.remove('hidden');
}

function closeEditStudentModal() {
    document.getElementById('edit-student-modal').classList.add('hidden');
    document.getElementById('edit-student-form').reset();
}

async function handleUpdateStudent(e) {
    e.preventDefault();
    const id = document.getElementById('edit-student-id').value;
    const form = e.target;
    const formData = new FormData(form);

    const studentData = {
        name: formData.get('name'),
        grade: formData.get('grade'),
        isFeesPaid: formData.get('isFeesPaid') === 'true'
    };

    try {
        await apiFetch(`/students/${id}`, 'PUT', studentData);
        alert('Student updated successfully!');
        closeEditStudentModal();
        loadStudents();
    } catch (error) {
        console.error('Error updating student:', error);
        alert('Failed to update student.');
    }
}

async function loadStudents() {
    try {
        const students = await apiFetch('/students');
        const tbody = document.getElementById('students-table-body');
        tbody.innerHTML = '';

        students.forEach(student => {
            const tr = document.createElement('tr');
            tr.innerHTML = `
                <td>${student.id}</td>
                <td>${student.name}</td>
                <td>${student.grade}</td>
                <td>
                    <span style="color: ${student.isFeesPaid ? 'var(--success)' : 'var(--danger)'}; font-weight: bold;">
                        ${student.isFeesPaid ? 'Yes' : 'No'}
                    </span>
                </td>
                <td>
                    ${!student.isFeesPaid ? `<button class="secondary" onclick="payFees(${student.id})">Pay Fees</button>` : ''}
                    <button class="secondary" onclick="openGradeModal(${student.id})">Assign Grade</button>
                    <button class="secondary" onclick='openEditStudentModal(${JSON.stringify(student).replace(/'/g, "&apos;")})'>Edit</button>
                    <button class="danger" onclick="deleteStudent(${student.id})">Delete</button>
                </td>
            `;
            tbody.appendChild(tr);
        });
    } catch (error) {
        console.error('Error loading students:', error);
        alert('Failed to load students.');
    }
}

async function handleCreateStudent(e) {
    e.preventDefault();
    const form = e.target;
    const formData = new FormData(form);

    // Convert string "true"/"false" to boolean
    const isFeesPaid = formData.get('isFeesPaid') === 'true';

    const studentData = {
        name: formData.get('name'),
        grade: formData.get('grade'),
        isFeesPaid: isFeesPaid
    };

    try {
        await apiFetch('/students', 'POST', studentData);
        form.reset();
        loadStudents();
    } catch (error) {
        console.error('Error creating student:', error);
        alert('Failed to create student.');
    }
}

async function deleteStudent(id) {
    if (!confirm('Are you sure you want to delete this student?')) return;

    try {
        await apiFetch(`/students/${id}`, 'DELETE');
        loadStudents();
    } catch (error) {
        console.error('Error deleting student:', error);
        alert('Failed to delete student.');
    }
}

async function payFees(id) {
    if (!confirm('Process fee payment for this student?')) return;

    try {
        await apiFetch(`/students/${id}/pay`, 'POST');
        alert('Fees paid successfully!');
    } catch (error) {
        console.error('Error paying fees:', error);
        alert('Failed to pay fees.');
    }
}

// Modal functions
function openGradeModal(studentId) {
    document.getElementById('grade-student-id').value = studentId;
    document.getElementById('grade-modal').classList.remove('hidden');
}

function closeGradeModal() {
    document.getElementById('grade-modal').classList.add('hidden');
    document.getElementById('assign-grade-form').reset();
}

async function handleAssignGrade(e) {
    e.preventDefault();
    const studentId = document.getElementById('grade-student-id').value;
    const subjectId = document.getElementById('grade-subject').value;
    const grade = document.getElementById('grade-value').value;

    const dto = {
        subjectId: parseInt(subjectId),
        grade: parseFloat(grade)
    };

    try {
        await apiFetch(`/students/${studentId}/grades`, 'POST', dto);
        alert('Grade assigned successfully!');
        closeGradeModal();
    } catch (error) {
        console.error('Error assigning grade:', error);
        alert('Failed to assign grade. Ensure the Subject ID exists.');
    }
}
