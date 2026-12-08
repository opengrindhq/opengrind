"""More checks on doctors' hours and free slots. The clinic's clock is fixed at Monday 15 March 2027, 09:00 clinic
time."""
import uuid

from clinic.tests.base import ClinicTestCase

OKAFOR = 1
VALE = 4


class DoctorHoursHiddenTest(ClinicTestCase):

    def test_blocks_on_several_days_in_any_order_are_accepted(self):
        okafor = self.sign_in("maya.okafor@clinic.test", "doctor-pass-1")
        response = self.set_hours(okafor, OKAFOR, [
            {"dayOfWeek": "TUESDAY", "start": "09:00", "end": "12:00"},
            {"dayOfWeek": "MONDAY", "start": "14:00", "end": "17:00"},
            {"dayOfWeek": "MONDAY", "start": "09:00", "end": "12:00"},
        ])
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["workingHours"], [
            {"dayOfWeek": "MONDAY", "start": "09:00", "end": "12:00"},
            {"dayOfWeek": "MONDAY", "start": "14:00", "end": "17:00"},
            {"dayOfWeek": "TUESDAY", "start": "09:00", "end": "12:00"},
        ])

    def test_the_last_slot_can_be_booked(self):
        response = self.book(self.new_patient(), OKAFOR, "2027-03-16T11:30:00")
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["endsAt"], "2027-03-16T12:00:00")

    def test_dr_vale_lists_thursday_in_his_hours(self):
        response = self.client.get(f"/api/doctors/{VALE}")
        self.assertEqual(response.status_code, 200)
        thursday = [h for h in response.json()["workingHours"] if h["dayOfWeek"] == "THURSDAY"]
        self.assertEqual(thursday, [{"dayOfWeek": "THURSDAY", "start": "14:00", "end": "17:00"}])

    def test_new_hours_change_the_free_slots(self):
        okafor = self.sign_in("maya.okafor@clinic.test", "doctor-pass-1")
        hours = self.set_hours(okafor, OKAFOR, [{"dayOfWeek": "TUESDAY", "start": "09:00", "end": "10:15"}])
        self.assertEqual(hours.status_code, 200)
        response = self.client.get(f"/api/doctors/{OKAFOR}/slots?date=2027-03-16")
        self.assertEqual([s["startsAt"] for s in response.json()["slots"]],
                         ["2027-03-16T09:00:00", "2027-03-16T09:30:00"])

    def test_a_booked_slot_is_not_offered(self):
        self.assertEqual(self.book(self.new_patient(), OKAFOR, "2027-03-16T10:00:00").status_code, 201)
        starts = [s["startsAt"] for s in self.client.get(f"/api/doctors/{OKAFOR}/slots?date=2027-03-16").json()["slots"]]
        self.assertNotIn("2027-03-16T10:00:00", starts)
        self.assertIn("2027-03-16T09:30:00", starts)
        self.assertIn("2027-03-16T10:30:00", starts)

    def test_a_patient_cannot_change_the_hours(self):
        ana = self.sign_in("ana.silva@clinic.test", "patient-pass-1")
        response = self.set_hours(ana, OKAFOR, [{"dayOfWeek": "MONDAY", "start": "09:00", "end": "12:00"}])
        self.assertEqual(response.status_code, 403)

    def set_hours(self, token, doctor_id, blocks):
        return self.client.put(f"/api/doctors/{doctor_id}/hours", {"blocks": blocks}, content_type="application/json",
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
