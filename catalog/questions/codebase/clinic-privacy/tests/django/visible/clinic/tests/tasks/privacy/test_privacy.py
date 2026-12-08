"""Who may read what, over HTTP, against the seed data in the README. Ana Silva has patient id 1 (user 6), Ben Carter
patient 2; Dr Okafor is doctor 1 and saw Ana and Ben on Monday 1 March. A token is a URL-safe Base64 payload,
userId:role:expiresAtEpochSecond, a dot and a signature. The clock is fixed at Monday 15 March 2027, 09:00 clinic
time."""
import base64

from clinic.tests.base import ClinicTestCase


class PrivacyTest(ClinicTestCase):

    def test_a_token_with_a_changed_role_is_refused(self):
        forged = self.tampered(self.login("ana.silva@clinic.test", "patient-pass-1"),
                               lambda p: p.replace(":PATIENT:", ":ADMIN:"))
        self.assertEqual(self.get_as(forged, "/api/reports/daily?date=2027-03-08").status_code, 401)

    def test_a_patient_cannot_read_another_patients_record(self):
        response = self.get_as(self.login("ben.carter@clinic.test", "patient-pass-1"), "/api/patients/1")
        self.assertEqual(response.status_code, 403)

    def test_a_doctors_day_list_holds_only_their_visits(self):
        response = self.get_as(self.login("maya.okafor@clinic.test", "doctor-pass-1"),
                               "/api/doctors/1/appointments?date=2027-03-01")
        self.assertEqual(response.status_code, 200)
        visits = response.json()
        self.assertEqual(len(visits), 2)
        self.assertEqual(visits[0]["doctorId"], 1)
        self.assertEqual(visits[1]["doctorId"], 1)

    def test_a_patient_reads_their_own_record(self):
        response = self.get_as(self.login("ana.silva@clinic.test", "patient-pass-1"), "/api/patients/1")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["fullName"], "Ana Silva")

    def test_a_doctor_reads_any_patients_record(self):
        response = self.get_as(self.login("henrik.vale@clinic.test", "doctor-pass-1"), "/api/patients/2")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["fullName"], "Ben Carter")

    def test_the_desk_sets_a_patients_insurance(self):
        response = self.put_as(self.login("admin@clinic.test", "admin-pass-1"), "/api/admin/patients/2/insurance",
                               {"insurer": "Harbor Mutual", "coverPercent": 50})
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["id"], 2)
        self.assertEqual(response.json()["insurer"], "Harbor Mutual")
        self.assertEqual(response.json()["insuranceCoverPercent"], 50)

    def test_clearing_the_insurer_sets_the_cover_to_zero(self):
        desk = self.login("admin@clinic.test", "admin-pass-1")
        response = self.put_as(desk, "/api/admin/patients/1/insurance", {"insurer": None, "coverPercent": 80})
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["insuranceCoverPercent"], 0)
        record = self.get_as(desk, "/api/patients/1").json()
        self.assertIsNone(record["insurer"])
        self.assertEqual(record["insuranceCoverPercent"], 0)

    @staticmethod
    def tampered(token, change):
        """The token with its payload changed by `change`, the signature kept as it was."""
        encoded, signature = token.split(".", 1)
        payload = base64.urlsafe_b64decode(encoded + "=" * (-len(encoded) % 4)).decode("utf-8")
        return base64.urlsafe_b64encode(change(payload).encode("utf-8")).decode("ascii").rstrip("=") + "." + signature

    def get_as(self, token, path):
        return self.client.get(path, headers=self.auth(token))

    def put_as(self, token, path, body):
        return self.client.put(path, body, content_type="application/json", headers=self.auth(token))

    @staticmethod
    def auth(token):
        return {"Authorization": "Bearer " + token}

    def login(self, email, password):
        response = self.client.post("/api/auth/login", {"email": email, "password": password},
                                    content_type="application/json")
        self.assertEqual(response.status_code, 200)
        return response.json()["token"]
