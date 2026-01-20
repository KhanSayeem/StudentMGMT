document.addEventListener('DOMContentLoaded', () => {
    loadSubjects();
    document.getElementById('create-subject-form').addEventListener('submit', handleCreateSubject);
    document.getElementById('edit-subject-form').addEventListener('submit', handleUpdateSubject);
});

// Edit Subject Logic
function openEditSubjectModal(subject) {
    document.getElementById('edit-subject-id').value = subject.id;
    document.getElementById('edit-subject-name').value = subject.name;
    document.getElementById('edit-subject-maxScore').value = subject.maxScore;
    document.getElementById('edit-subject-modal').classList.remove('hidden');
}

function closeEditSubjectModal() {
    document.getElementById('edit-subject-modal').classList.add('hidden');
    document.getElementById('edit-subject-form').reset();
}

async function handleUpdateSubject(e) {
    e.preventDefault();
    const id = document.getElementById('edit-subject-id').value;
    const form = e.target;
    const formData = new FormData(form);

    const subjectData = {
        name: formData.get('name'),
        maxScore: parseFloat(formData.get('maxScore'))
    };

    try {
        await apiFetch(`/subjects/${id}`, 'PUT', subjectData);
        alert('Subject updated successfully!');
        closeEditSubjectModal();
        loadSubjects();
    } catch (error) {
        console.error('Error updating subject:', error);
        alert(`Failed to update subject: ${error.message}`);
    }
}

async function deleteSubject(id) {
    if (!confirm('Are you sure you want to delete this subject?')) return;

    try {
        await apiFetch(`/subjects/${id}`, 'DELETE');
        loadSubjects();
    } catch (error) {
        console.error('Error deleting subject:', error);
        alert(`Failed to delete subject: ${error.message}`);
    }
}

async function loadSubjects() {
    try {
        const subjects = await apiFetch('/subjects');
        renderSubjects(subjects);
        document.getElementById('search-query').value = '';
    } catch (error) {
        console.error('Error loading subjects:', error);
        alert('Failed to load subjects.');
    }
}

function renderSubjects(subjects) {
    const tbody = document.getElementById('subjects-table-body');
    tbody.innerHTML = '';

    if (subjects.length === 0) {
        tbody.innerHTML = '<tr><td colspan="3">No subjects found.</td></tr>';
        return;
    }

    subjects.forEach(subject => {
        const tr = document.createElement('tr');
        tr.innerHTML = `
            <td>${subject.id}</td>
            <td>${subject.name}</td>
            <td>${subject.maxScore}</td>
            <td>
                <button class="secondary" onclick='openEditSubjectModal(${JSON.stringify(subject).replace(/'/g, "&apos;")})'>Edit</button>
                <button class="danger" onclick="deleteSubject(${subject.id})">Delete</button>
            </td>
        `;
        tbody.appendChild(tr);
    });
}

async function handleCreateSubject(e) {
    e.preventDefault();
    const form = e.target;
    const formData = new FormData(form);

    const subjectData = {
        name: formData.get('name'),
        maxScore: parseFloat(formData.get('maxScore'))
    };

    try {
        await apiFetch('/subjects', 'POST', subjectData);
        form.reset();
        loadSubjects();
        alert('Subject added successfully!');
    } catch (error) {
        console.error('Error creating subject:', error);
        alert('Failed to create subject.');
    }
}

async function searchSubjects() {
    const query = document.getElementById('search-query').value;
    if (!query) {
        loadSubjects();
        return;
    }

    try {
        const results = await apiFetch(`/subjects/search?query=${encodeURIComponent(query)}`);
        // The search endpoint returns SubjectSearchResultDto, mapping might be needed if structure differs
        // Assuming similar structure or simple list of subjects
        renderSubjects(results);
    } catch (error) {
        console.error('Error searching subjects:', error);
        alert('Failed to search subjects.');
    }
}
