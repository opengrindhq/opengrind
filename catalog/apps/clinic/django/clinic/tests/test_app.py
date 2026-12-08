from clinic.tests.base import ClinicTestCase


class ClinicApplicationTests(ClinicTestCase):

    def test_doctors_are_listed_without_signing_in(self):
        response = self.client.get("/api/doctors")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(len(response.json()), 4)
        self.assertEqual(response.json()[0]["fullName"], "Dr Henrik Vale")

    def test_signed_in_user_sees_their_profile(self):
        login = self.client.post("/api/auth/login", {"email": "ana.silva@clinic.test", "password": "patient-pass-1"},
                                 content_type="application/json")
        self.assertEqual(login.status_code, 200)
        response = self.client.get("/api/me", headers={"Authorization": "Bearer " + login.json()["token"]})
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["role"], "PATIENT")
        self.assertEqual(response.json()["patientId"], 1)

    def test_wrong_password_is_rejected(self):
        response = self.client.post("/api/auth/login",
                                    {"email": "ana.silva@clinic.test", "password": "not-her-password"},
                                    content_type="application/json")
        self.assertEqual(response.status_code, 401)
        self.assertEqual(response.json()["error"], "invalid email or password")

    def test_protected_endpoints_need_a_token(self):
        response = self.client.get("/api/appointments/mine")
        self.assertEqual(response.status_code, 401)
        self.assertEqual(response.json()["error"], "authentication required")
