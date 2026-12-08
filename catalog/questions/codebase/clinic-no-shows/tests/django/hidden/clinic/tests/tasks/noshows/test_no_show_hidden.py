import uuid

from clinic.tests.base import ClinicTestCase


class NoShowHiddenTest(ClinicTestCase):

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

    def test_a_patient_cannot_mark_someone_elses_visit_as_missed(self):
        response = self.no_show(self.login("ana.silva@clinic.test", "patient-pass-1"), 14)
        self.assertEqual(response.status_code, 403)

    def test_the_note_is_kept_when_no_fee_is_charged(self):
        response = self.no_show(self.login("maya.okafor@clinic.test", "doctor-pass-1"), 13,
                                {"note": "Left a voicemail", "chargeFee": False})
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["note"], "Left a voicemail")
        self.assertIsNone(response.json()["invoiceId"])

    def test_a_visit_is_marked_missed_only_once(self):
        okafor = self.login("maya.okafor@clinic.test", "doctor-pass-1")
        self.assertEqual(self.no_show(okafor, 13).status_code, 200)
        self.assertEqual(self.no_show(okafor, 13).status_code, 409)

    def test_a_completed_visit_cannot_be_marked_as_missed(self):
        response = self.no_show(self.login("maya.okafor@clinic.test", "doctor-pass-1"), 2)
        self.assertEqual(response.status_code, 409)

    def test_a_visit_that_has_not_started_cannot_be_marked(self):
        response = self.no_show(self.login("maya.okafor@clinic.test", "doctor-pass-1"), self.new_booking)
        self.assertEqual(response.status_code, 409)

    def test_another_doctor_cannot_mark_the_visit(self):
        response = self.no_show(self.login("tomas.lindqvist@clinic.test", "doctor-pass-1"), 13)
        self.assertEqual(response.status_code, 403)

    def test_the_missed_report_for_one_day(self):
        response = self.get_as(self.login("admin@clinic.test", "admin-pass-1"),
                               "/api/reports/missed?from=2027-03-09&to=2027-03-09")
        self.assertEqual(response.status_code, 200)
        doctors = response.json()["doctors"]
        self.assertEqual(len(doctors), 1)
        self.assertEqual(doctors[0]["doctorId"], 4)
        self.assertEqual(doctors[0]["noShows"], 1)
        self.assertEqual(doctors[0]["lateCancellations"], 0)

    def test_doctors_cannot_read_the_missed_report(self):
        response = self.get_as(self.login("maya.okafor@clinic.test", "doctor-pass-1"),
                               "/api/reports/missed?from=2027-03-08&to=2027-03-14")
        self.assertEqual(response.status_code, 403)

    def test_a_doctor_sees_a_patients_attendance(self):
        response = self.get_as(self.login("maya.okafor@clinic.test", "doctor-pass-1"), "/api/patients/4/attendance")
        self.assertEqual(response.status_code, 200)
        body = response.json()
        self.assertEqual(body["completed"], 0)
        self.assertEqual(body["noShows"], 1)
        self.assertEqual(body["lateCancellations"], 1)
        self.assertEqual(body["upcoming"], 1)

    def test_the_desk_sees_attendance_with_only_late_cancellations_counted(self):
        response = self.get_as(self.login("admin@clinic.test", "admin-pass-1"), "/api/patients/6/attendance")
        self.assertEqual(response.status_code, 200)
        body = response.json()
        self.assertEqual(body["completed"], 1)
        self.assertEqual(body["noShows"], 0)
        self.assertEqual(body["lateCancellations"], 1)
        self.assertEqual(body["upcoming"], 1)

    def test_the_attendance_of_an_unknown_patient_is_not_found(self):
        response = self.get_as(self.login("admin@clinic.test", "admin-pass-1"), "/api/patients/999/attendance")
        self.assertEqual(response.status_code, 404)
        self.assertEqual(response.json()["error"], "patient 999 not found")

    def no_show(self, token, appointment_id, body=None):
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
