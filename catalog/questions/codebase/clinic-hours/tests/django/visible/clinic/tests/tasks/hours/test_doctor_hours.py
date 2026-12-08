"""Doctors' weekly hours and the free slots worked out from them, over HTTP. The clinic's clock is fixed at Monday
15 March 2027, 09:00 clinic time (see clinic/tests/base.py)."""
from clinic.tests.base import ClinicTestCase

OKAFOR = 1
VALE = 4


class DoctorHoursTest(ClinicTestCase):

    def test_blocks_given_out_of_order_are_accepted(self):
        okafor = self.sign_in("maya.okafor@clinic.test", "doctor-pass-1")
        response = self.set_hours(okafor, OKAFOR, [
            {"dayOfWeek": "MONDAY", "start": "13:00", "end": "15:00"},
            {"dayOfWeek": "MONDAY", "start": "09:00", "end": "12:00"},
        ])
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["workingHours"], [
            {"dayOfWeek": "MONDAY", "start": "09:00", "end": "12:00"},
            {"dayOfWeek": "MONDAY", "start": "13:00", "end": "15:00"},
        ])

    def test_the_last_slot_of_the_morning_is_offered(self):
        response = self.client.get(f"/api/doctors/{OKAFOR}/slots?date=2027-03-16")
        self.assertEqual(response.status_code, 200)
        slots = response.json()["slots"]
        self.assertEqual(len(slots), 6)
        self.assertEqual(slots[5]["startsAt"], "2027-03-16T11:30:00")
        self.assertEqual(slots[5]["endsAt"], "2027-03-16T12:00:00")

    def test_dr_vale_has_thursday_slots(self):
        response = self.client.get(f"/api/doctors/{VALE}/slots?date=2027-03-18")
        self.assertEqual(response.status_code, 200)
        self.assertTrue(response.json()["slots"], "no slots on Thursday")
        self.assertEqual(response.json()["slots"][0]["startsAt"], "2027-03-18T14:00:00")

    def test_overlapping_blocks_are_rejected(self):
        okafor = self.sign_in("maya.okafor@clinic.test", "doctor-pass-1")
        response = self.set_hours(okafor, OKAFOR, [
            {"dayOfWeek": "MONDAY", "start": "09:00", "end": "12:00"},
            {"dayOfWeek": "MONDAY", "start": "11:00", "end": "13:00"},
        ])
        self.assertEqual(response.status_code, 400)
        self.assertIn("overlap", response.json()["error"])

    def test_another_doctor_cannot_change_the_hours(self):
        lindqvist = self.sign_in("tomas.lindqvist@clinic.test", "doctor-pass-1")
        response = self.set_hours(lindqvist, OKAFOR, [{"dayOfWeek": "MONDAY", "start": "09:00", "end": "12:00"}])
        self.assertEqual(response.status_code, 403)

    def test_a_block_that_ends_before_it_starts_is_rejected(self):
        okafor = self.sign_in("maya.okafor@clinic.test", "doctor-pass-1")
        response = self.set_hours(okafor, OKAFOR, [{"dayOfWeek": "FRIDAY", "start": "12:00", "end": "09:00"}])
        self.assertEqual(response.status_code, 400)

    def set_hours(self, token, doctor_id, blocks):
        return self.client.put(f"/api/doctors/{doctor_id}/hours", {"blocks": blocks}, content_type="application/json",
                               headers={"Authorization": "Bearer " + token})

    def sign_in(self, email, password):
        login = self.client.post("/api/auth/login", {"email": email, "password": password}, content_type="application/json")
        self.assertEqual(login.status_code, 200)
        return login.json()["token"]
