import requests
import json

BASE_URL = "http://localhost:5027/api/subjects"

def test_subjects():
    print("1. Getting all subjects...")
    try:
        r = requests.get(BASE_URL)
        r.raise_for_status()
        subjects = r.json()
        print(f"Found {len(subjects)} subjects.")
        if not subjects:
            print("No subjects found! Seeding failed?")
            return
        
        target = subjects[0]
        id = target['id']
        print(f"Targeting Subject ID: {id} ({target['name']})")
        
        print("\n2. Updating subject...")
        update_payload = {
            "name": f"{target['name']} Updated",
            "maxScore": 200
        }
        r = requests.put(f"{BASE_URL}/{id}", json=update_payload)
        if r.status_code == 204:
            print("Update Success (204).")
        else:
            print(f"Update Failed: {r.status_code} - {r.text}")
            
        print("\n3. Verifying update...")
        r = requests.get(BASE_URL)
        updated_subjects = r.json()
        updated_subject = next((s for s in updated_subjects if s['id'] == id), None)
        if updated_subject and updated_subject['maxScore'] == 200:
            print("Verification Success: MaxScore updated.")
        else:
            print(f"Verification Failed: {updated_subject}")

    except Exception as e:
        print(f"Error: {e}")

if __name__ == "__main__":
    test_subjects()
