"""Missed visits, over HTTP, against the seed data in the README. Appointment 13 is Ana Silva's visit with Dr Okafor
on Friday 12 March, still booked: nobody has closed it. 15 was cancelled. The clock is fixed at Monday 15 March
2027, 09:00 clinic time."""
import uuid

from clinic.tests.base import ClinicTestCase


class NoShowTest(ClinicTestCase):

    def setUp(self):
        """A new patient, signed in, with a visit booked with Dr Okafor tomorrow at 10:00."""
        email = f"p-{uuid.uuid4()}@example.test"
        account = {"email": email, "password": "long-enough-1", "fullName": "New Patient"}
        self.assertEqual(self.client.post("/api/auth/register", account, content_type="application/json").status_code, 201)
        self.new_patient = self.login(email, "long-enough-1")
        booked = self.client.post("/api/appointments", {"doctorId": 1, "startsAt": "2027-03-16T10:00:00"},
                                  content_type="application/json", headers=self.auth(self.new_patient))
        self.assertEqual(booked.status_code, 201)
        self.new_booking = booked.json()["id"]

    def test_a_patient_cannot_mark_their_own_visit_as_missed(self):
        response = self.no_show(self.login("ana.silva@clinic.test", "patient-pass-1"), 13)
        self.assertEqual(response.status_code, 403)

    def test_the_doctor_marks_a_no_show_and_charges_the_fee(self):
        response = self.no_show(self.login("maya.okafor@clinic.test", "doctor-pass-1"), 13,
                                {"note": "No answer on two calls", "chargeFee": True})
        self.assertEqual(response.status_code, 200)
        body = response.json()
        self.assertEqual(body["status"], "NO_SHOW")
        self.assertEqual(body["note"], "No answer on two calls")
        self.assertIsNotNone(body["invoiceId"])
        invoice = self.get_as(self.login("admin@clinic.test", "admin-pass-1"), f"/api/invoices/{body['invoiceId']}")
        self.assertEqual(invoice.status_code, 200)
        self.assertEqual(invoice.json()["status"], "ISSUED")
        self.assertEqual(invoice.json()["lines"][0]["description"], "Missed appointment fee")
        self.assertEqual(invoice.json()["insuranceShare"], "0.00")
        self.assertEqual(invoice.json()["patientDue"], "40.00")

    def test_a_cancelled_visit_cannot_be_marked_as_missed(self):
        response = self.no_show(self.login("maya.okafor@clinic.test", "doctor-pass-1"), 15)
        self.assertEqual(response.status_code, 409)

    def test_the_missed_report_counts_only_the_chosen_week(self):
        response = self.get_as(self.login("admin@clinic.test", "admin-pass-1"),
                               "/api/reports/missed?from=2027-03-08&to=2027-03-14")
        self.assertEqual(response.status_code, 200)
        doctors = response.json()["doctors"]
        self.assertEqual(len(doctors), 2)
        self.assertEqual(doctors[0]["doctorId"], 1)
        self.assertEqual(doctors[0]["noShows"], 1)
        self.assertEqual(doctors[0]["lateCancellations"], 1)
        self.assertEqual(doctors[0]["missed"], 2)
        self.assertEqual(doctors[1]["doctorId"], 4)
        self.assertEqual(doctors[1]["missed"], 1)

    def test_patients_can_still_cancel_their_own_visits(self):
        response = self.client.post(f"/api/appointments/{self.new_booking}/cancel", headers=self.auth(self.new_patient))
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["status"], "CANCELLED")
        self.assertIs(response.json()["lateCancellation"], False)

    def test_the_desk_marks_a_no_show_without_a_body(self):
        response = self.no_show(self.login("admin@clinic.test", "admin-pass-1"), 14)
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["status"], "NO_SHOW")
        self.assertIsNone(response.json()["note"])
        self.assertIsNone(response.json()["invoiceId"])

    def test_a_patient_sees_their_own_attendance(self):
        response = self.get_as(self.login("ana.silva@clinic.test", "patient-pass-1"), "/api/patients/1/attendance")
        self.assertEqual(response.status_code, 200)
        body = response.json()
        self.assertEqual(body["patientId"], 1)
        self.assertEqual(body["completed"], 2)
        self.assertEqual(body["noShows"], 0)
        self.assertEqual(body["lateCancellations"], 0)
        self.assertEqual(body["upcoming"], 1)

    def test_a_new_patients_attendance_shows_their_booking(self):
        patient_id = self.get_as(self.new_patient, "/api/me").json()["patientId"]
        response = self.get_as(self.new_patient, f"/api/patients/{patient_id}/attendance")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["completed"], 0)
        self.assertEqual(response.json()["upcoming"], 1)

    def test_a_patient_cannot_see_another_patients_attendance(self):
        response = self.get_as(self.new_patient, "/api/patients/1/attendance")
        self.assertEqual(response.status_code, 403)

    def no_show(self, token, appointment_id, body=None):
        """Marks a no-show; with no body, the request has none."""
        path = f"/api/appointments/{appointment_id}/no-show"
        if body is None:
            return self.client.generic("POST", path, headers=self.auth(token))
        return self.client.post(path, body, content_type="application/json", headers=self.auth(token))

    def get_as(self, token, path):
        return self.client.get(path, headers=self.auth(token))

    @staticmethod
    def auth(token):
        return {"Authorization": "Bearer " + token}

    def login(self, email, password):
        response = self.client.post("/api/auth/login", {"email": email, "password": password},
                                    content_type="application/json")
        self.assertEqual(response.status_code, 200)
        return response.json()["token"]
