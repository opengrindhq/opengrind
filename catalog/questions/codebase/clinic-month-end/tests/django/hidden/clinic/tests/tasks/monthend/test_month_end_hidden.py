from clinic.tests.base import ClinicTestCase


class MonthEndHiddenTest(ClinicTestCase):

    def setUp(self):
        billed = self.post_as(self.login("maya.okafor@clinic.test", "doctor-pass-1"), "/api/invoices",
                              {"appointmentId": 2,
                               "lines": [{"description": "Consultation", "quantity": 1, "unitPrice": "80.00"}]})
        self.assertEqual(billed.status_code, 201)
        self.bens_invoice = billed.json()["id"]
        issued = self.post_as(self.login("admin@clinic.test", "admin-pass-1"), f"/api/invoices/{self.bens_invoice}/issue")
        self.assertEqual(issued.status_code, 200)

    def test_a_patient_cannot_void_their_own_invoice(self):
        response = self.post_as(self.login("ben.carter@clinic.test", "patient-pass-1"),
                                f"/api/invoices/{self.bens_invoice}/void")
        self.assertEqual(response.status_code, 403)

    def test_a_draft_cannot_be_paid(self):
        billed = self.post_as(self.login("tomas.lindqvist@clinic.test", "doctor-pass-1"), "/api/invoices",
                              {"appointmentId": 7,
                               "lines": [{"description": "Skin check", "quantity": 1, "unitPrice": "120.00"}]})
        self.assertEqual(billed.status_code, 201)
        response = self.post_as(self.login("ana.silva@clinic.test", "patient-pass-1"),
                                f"/api/invoices/{billed.json()['id']}/pay")
        self.assertEqual(response.status_code, 409)

    def test_another_patient_cannot_pay_the_invoice(self):
        response = self.post_as(self.login("ana.silva@clinic.test", "patient-pass-1"),
                                f"/api/invoices/{self.bens_invoice}/pay")
        self.assertEqual(response.status_code, 403)

    def test_a_one_day_revenue_report(self):
        response = self.get_as(self.login("admin@clinic.test", "admin-pass-1"),
                               "/api/reports/revenue?from=2027-03-02&to=2027-03-02")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["invoices"], 1)

    def test_todays_revenue_adds_the_new_invoice(self):
        response = self.get_as(self.login("admin@clinic.test", "admin-pass-1"),
                               "/api/reports/revenue?from=2027-03-15&to=2027-03-16")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["patientDue"], "80.00")

    def test_paying_twice_is_a_conflict(self):
        ben = self.login("ben.carter@clinic.test", "patient-pass-1")
        self.assertEqual(self.post_as(ben, f"/api/invoices/{self.bens_invoice}/pay").status_code, 200)
        self.assertEqual(self.post_as(ben, f"/api/invoices/{self.bens_invoice}/pay").status_code, 409)

    def test_a_doctor_cannot_list_patient_invoices(self):
        response = self.get_as(self.login("maya.okafor@clinic.test", "doctor-pass-1"), "/api/invoices/mine")
        self.assertEqual(response.status_code, 403)

    def test_the_list_holds_only_the_patients_own_invoices(self):
        response = self.get_as(self.login("david.mensah@clinic.test", "patient-pass-1"), "/api/invoices/mine")
        self.assertEqual(response.status_code, 200)
        invoices = response.json()
        self.assertEqual(len(invoices), 1)
        self.assertEqual(invoices[0]["id"], 2)
        self.assertEqual(invoices[0]["patientId"], 4)

    def test_the_invoice_list_needs_a_token(self):
        response = self.client.get("/api/invoices/mine")
        self.assertEqual(response.status_code, 401)

    def post_as(self, token, path, body=None):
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
