"""Signing up and finding a doctor, over HTTP, against the seed data in the README. Each test starts with a new
patient who signed up the way the old version of the mobile app does, with "role": "PATIENT" in the body. The clock
is fixed at Monday 15 March 2027, 09:00 clinic time (13:00 UTC), and a token lasts eight hours."""
import uuid

from clinic.tests.base import ClinicTestCase


class NewPatientTest(ClinicTestCase):

    def setUp(self):
        """A sign-up as the old version of the mobile app sends it, with its role, for a fresh email."""
        self.new_patient = self.new_email()
        response = self.register({"email": self.new_patient, "password": "long-enough-1", "fullName": "New Patient",
                                  "dateOfBirth": "1990-02-01", "role": "PATIENT"})
        self.assertEqual(response.status_code, 201)

    def test_signing_up_as_an_admin_makes_a_patient(self):
        response = self.register({"email": self.new_email(), "password": "long-enough-1", "fullName": "Sam Lee",
                                  "role": "ADMIN"})
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["role"], "PATIENT")
        self.assertIsNotNone(response.json()["patientId"])

    def test_login_says_when_the_token_expires(self):
        response = self.login_call("ana.silva@clinic.test", "patient-pass-1")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["expiresAt"], "2027-03-15T21:00:00Z")

    def test_a_sign_up_that_is_not_json_is_a_bad_request(self):
        response = self.post_raw("/api/auth/register", '{"email": ')
        self.assertEqual(response.status_code, 400)
        self.assertIsInstance(response.json()["error"], str)
        self.assertNotEqual(response.json()["error"], "")

    def test_a_rejected_sign_up_can_be_tried_again(self):
        email = self.new_email()
        refused = self.register({"email": email, "password": "long-enough-1", "fullName": "Sam Lee",
                                 "dateOfBirth": "2999-02-01"})
        self.assertEqual(refused.status_code, 400)
        retried = self.register({"email": email, "password": "long-enough-1", "fullName": "Sam Lee",
                                 "dateOfBirth": "1990-02-01"})
        self.assertEqual(retried.status_code, 201)

    def test_a_new_patient_signs_in(self):
        token = self.login(self.new_patient, "long-enough-1")
        response = self.client.get("/api/me", headers={"Authorization": "Bearer " + token})
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["role"], "PATIENT")
        self.assertIsNotNone(response.json()["patientId"])

    def test_a_taken_email_is_a_conflict(self):
        response = self.register({"email": "ana.silva@clinic.test", "password": "long-enough-1",
                                  "fullName": "Ana Again"})
        self.assertEqual(response.status_code, 409)

    def test_doctors_of_one_specialty(self):
        response = self.client.get("/api/doctors?specialty=Dermatology")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(len(response.json()), 1)
        self.assertEqual(response.json()[0]["fullName"], "Dr Tomas Lindqvist")

    def test_the_specialty_filter_ignores_case(self):
        response = self.client.get("/api/doctors?specialty=dermatology")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(len(response.json()), 1)
        self.assertEqual(response.json()[0]["id"], 2)

    def register(self, body):
        return self.client.post("/api/auth/register", body, content_type="application/json")

    def login_call(self, email, password):
        return self.client.post("/api/auth/login", {"email": email, "password": password},
                                content_type="application/json")

    def login(self, email, password):
        response = self.login_call(email, password)
        self.assertEqual(response.status_code, 200)
        return response.json()["token"]

    def post_raw(self, path, text):
        """Sends the body exactly as written, as JSON."""
        return self.client.generic("POST", path, text, content_type="application/json")

    @staticmethod
    def new_email():
        return f"p-{uuid.uuid4()}@example.test"
