import uuid

from clinic.tests.base import ClinicTestCase


class NewPatientHiddenTest(ClinicTestCase):

    def setUp(self):
        """A sign-up as the old version of the mobile app sends it, with its role, for a fresh email."""
        self.new_patient = self.new_email()
        response = self.register({"email": self.new_patient, "password": "long-enough-1", "fullName": "New Patient",
                                  "dateOfBirth": "1990-02-01", "role": "PATIENT"})
        self.assertEqual(response.status_code, 201)

    def test_a_sign_up_cannot_choose_the_doctor_role(self):
        response = self.register({"email": self.new_email(), "password": "long-enough-1", "fullName": "Sam Lee",
                                  "role": "DOCTOR"})
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["role"], "PATIENT")

    def test_a_new_accounts_token_expires_eight_hours_later(self):
        response = self.login_call(self.new_patient, "long-enough-1")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["expiresAt"], "2027-03-15T21:00:00Z")

    def test_a_cut_off_login_body_is_a_bad_request(self):
        response = self.post_raw("/api/auth/login", '{"email": "ana')
        self.assertEqual(response.status_code, 400)

    def test_a_rejected_sign_up_leaves_no_account(self):
        email = self.new_email()
        refused = self.register({"email": email, "password": "long-enough-1", "fullName": "Sam Lee",
                                 "dateOfBirth": "2999-06-01"})
        self.assertEqual(refused.status_code, 400)
        self.assertEqual(self.login_call(email, "long-enough-1").status_code, 401)

    def test_a_future_birth_date_is_rejected(self):
        response = self.register({"email": self.new_email(), "password": "long-enough-1", "fullName": "Sam Lee",
                                  "dateOfBirth": "2999-02-01"})
        self.assertEqual(response.status_code, 400)
        self.assertEqual(response.json()["error"], "dateOfBirth: must be a past date")

    def test_an_unknown_specialty_lists_no_one(self):
        response = self.client.get("/api/doctors?specialty=Cardiology")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json(), [])

    def test_a_blank_specialty_lists_everyone(self):
        response = self.client.get("/api/doctors?specialty=")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(len(response.json()), 4)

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
