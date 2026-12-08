"""More checks on the reminder job. The clinic's clock is fixed at Monday 15 March 2027, 09:00 clinic time."""
import uuid

from clinic.tests.base import ClinicTestCase

OKAFOR = 1
ANAS_TUESDAY_VISIT = 18


class ReminderHiddenTest(ClinicTestCase):

    def test_a_moved_visit_is_reminded_again(self):
        self.assertEqual(self.book(self.new_patient(), OKAFOR, "2027-03-15T11:00:00").status_code, 201)
        desk = self.sign_in("admin@clinic.test", "admin-pass-1")
        self.assertEqual(self.run_reminders(desk).status_code, 200)
        david = self.sign_in("david.mensah@clinic.test", "patient-pass-1")
        moved = self.client.post("/api/appointments/16/reschedule", {"startsAt": "2027-03-15T15:30:00"},
                                 content_type="application/json", headers={"Authorization": "Bearer " + david})
        self.assertEqual(moved.status_code, 200)
        self.assertEqual(self.run_reminders(desk).json()["sent"], 1)

    def test_a_visit_exactly_a_day_ahead_is_reminded(self):
        self.assertEqual(self.book(self.new_patient(), OKAFOR, "2027-03-16T09:00:00").status_code, 201)
        response = self.run_reminders(self.sign_in("admin@clinic.test", "admin-pass-1"))
        self.assertEqual(response.json()["sent"], 3)

    def test_a_visit_just_over_a_day_ahead_waits(self):
        ana = self.sign_in("ana.silva@clinic.test", "patient-pass-1")
        cancel = self.client.post(f"/api/appointments/{ANAS_TUESDAY_VISIT}/cancel", headers={"Authorization": "Bearer " + ana})
        self.assertEqual(cancel.status_code, 200)
        self.assertEqual(self.book(self.new_patient(), OKAFOR, "2027-03-16T09:30:00").status_code, 201)
        response = self.run_reminders(self.sign_in("admin@clinic.test", "admin-pass-1"))
        self.assertEqual(response.json()["sent"], 1)

    def test_a_doctor_cannot_run_the_reminders(self):
        response = self.run_reminders(self.sign_in("maya.okafor@clinic.test", "doctor-pass-1"))
        self.assertEqual(response.status_code, 403)

    def test_a_doctor_cannot_change_a_patients_insurance(self):
        okafor = self.sign_in("maya.okafor@clinic.test", "doctor-pass-1")
        response = self.set_insurance(okafor, 2, {"insurer": "Harbor Mutual", "coverPercent": 50})
        self.assertEqual(response.status_code, 403)

    def test_the_desk_still_sets_insurance(self):
        desk = self.sign_in("admin@clinic.test", "admin-pass-1")
        response = self.set_insurance(desk, 2, {"insurer": "Harbor Mutual", "coverPercent": 50})
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["insurer"], "Harbor Mutual")

    def run_reminders(self, token):
        return self.client.post("/api/admin/reminders/run", headers={"Authorization": "Bearer " + token})

    def set_insurance(self, token, patient_id, body):
        return self.client.put(f"/api/admin/patients/{patient_id}/insurance", body, content_type="application/json",
                               headers={"Authorization": "Bearer " + token})

    def book(self, token, doctor_id, starts_at):
        return self.client.post("/api/appointments", {"doctorId": doctor_id, "startsAt": starts_at, "reason": "Check-up"},
                                content_type="application/json", headers={"Authorization": "Bearer " + token})

    def sign_in(self, email, password):
        login = self.client.post("/api/auth/login", {"email": email, "password": password}, content_type="application/json")
        self.assertEqual(login.status_code, 200)
        return login.json()["token"]

    def new_patient(self):
        """Signs up a new patient and returns their token."""
        email = f"p-{uuid.uuid4()}@example.test"
        account = {"email": email, "password": "long-enough-1", "fullName": "Test Patient"}
        self.assertEqual(self.client.post("/api/auth/register", account, content_type="application/json").status_code, 201)
        return self.sign_in(email, "long-enough-1")
