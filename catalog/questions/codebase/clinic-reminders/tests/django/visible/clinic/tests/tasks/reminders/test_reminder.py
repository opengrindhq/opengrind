"""The reminder job, run by the front desk over HTTP. The clinic's clock is fixed at Monday 15 March 2027, 09:00
clinic time (see clinic/tests/base.py), and the job's timer is off in tests. The visits it starts from are in the
README's seed table; tests that count only their own bookings first have Ana cancel her visit on Tuesday."""
import uuid

from clinic.tests.base import ClinicTestCase

OKAFOR = 1
ANAS_TUESDAY_VISIT = 18


class ReminderTest(ClinicTestCase):

    def test_the_desk_runs_the_reminders(self):
        response = self.run_reminders(self.sign_in("admin@clinic.test", "admin-pass-1"))
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json(), {"sent": 2})

    def test_a_second_run_sends_nothing_new(self):
        desk = self.sign_in("admin@clinic.test", "admin-pass-1")
        self.assertEqual(self.run_reminders(desk).status_code, 200)
        second = self.run_reminders(desk)
        self.assertEqual(second.status_code, 200)
        self.assertEqual(second.json()["sent"], 0)

    def test_a_visit_later_today_is_reminded(self):
        self.cancel_anas_tuesday_visit()
        self.assertEqual(self.book(self.new_patient(), OKAFOR, "2027-03-15T11:00:00").status_code, 201)
        response = self.run_reminders(self.sign_in("admin@clinic.test", "admin-pass-1"))
        self.assertEqual(response.json()["sent"], 2)

    def test_a_patient_cannot_run_the_reminders(self):
        response = self.run_reminders(self.sign_in("ana.silva@clinic.test", "patient-pass-1"))
        self.assertEqual(response.status_code, 403)

    def test_a_cancelled_visit_is_not_reminded(self):
        self.cancel_anas_tuesday_visit()
        me = self.new_patient()
        booked = self.book(me, OKAFOR, "2027-03-15T11:00:00")
        self.assertEqual(booked.status_code, 201)
        self.assertEqual(self.cancel(me, booked.json()["id"]).status_code, 200)
        response = self.run_reminders(self.sign_in("admin@clinic.test", "admin-pass-1"))
        self.assertEqual(response.json()["sent"], 1)

    def test_a_visit_two_days_ahead_is_not_reminded_yet(self):
        self.cancel_anas_tuesday_visit()
        self.assertEqual(self.book(self.new_patient(), OKAFOR, "2027-03-17T10:00:00").status_code, 201)
        response = self.run_reminders(self.sign_in("admin@clinic.test", "admin-pass-1"))
        self.assertEqual(response.json()["sent"], 1)

    def run_reminders(self, token):
        return self.client.post("/api/admin/reminders/run", headers={"Authorization": "Bearer " + token})

    def cancel(self, token, appointment_id):
        return self.client.post(f"/api/appointments/{appointment_id}/cancel", headers={"Authorization": "Bearer " + token})

    def cancel_anas_tuesday_visit(self):
        ana = self.sign_in("ana.silva@clinic.test", "patient-pass-1")
        self.assertEqual(self.cancel(ana, ANAS_TUESDAY_VISIT).status_code, 200)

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
