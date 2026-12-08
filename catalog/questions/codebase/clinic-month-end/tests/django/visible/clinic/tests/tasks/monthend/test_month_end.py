"""Closing the month, over HTTP, against the seed data in the README. Before each test Dr Okafor bills Ben Carter's
completed visit of 1 March (appointment 2) and the desk issues the invoice. The clock is fixed at Monday 15 March
2027, 09:00 clinic time."""
from clinic.tests.base import ClinicTestCase


class MonthEndTest(ClinicTestCase):

    def setUp(self):
        """Dr Okafor bills appointment 2 (Ben Carter, no insurance) for a consultation; the desk issues it."""
        billed = self.post_as(self.login("maya.okafor@clinic.test", "doctor-pass-1"), "/api/invoices",
                              {"appointmentId": 2,
                               "lines": [{"description": "Consultation", "quantity": 1, "unitPrice": "80.00"}]})
        self.assertEqual(billed.status_code, 201)
        self.bens_invoice = billed.json()["id"]
        issued = self.post_as(self.login("admin@clinic.test", "admin-pass-1"), f"/api/invoices/{self.bens_invoice}/issue")
        self.assertEqual(issued.status_code, 200)

    def test_a_doctor_cannot_void_an_invoice(self):
        response = self.post_as(self.login("maya.okafor@clinic.test", "doctor-pass-1"),
                                f"/api/invoices/{self.bens_invoice}/void")
        self.assertEqual(response.status_code, 403)

    def test_a_patient_pays_their_issued_invoice(self):
        response = self.post_as(self.login("ben.carter@clinic.test", "patient-pass-1"),
                                f"/api/invoices/{self.bens_invoice}/pay")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["status"], "PAID")
        self.assertIsNotNone(response.json()["paidAt"])

    def test_the_revenue_report_includes_its_last_day(self):
        response = self.get_as(self.login("admin@clinic.test", "admin-pass-1"),
                               "/api/reports/revenue?from=2027-03-01&to=2027-03-04")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["invoices"], 3)

    def test_the_revenue_report_splits_insurer_and_patient(self):
        response = self.get_as(self.login("admin@clinic.test", "admin-pass-1"),
                               "/api/reports/revenue?from=2027-03-01&to=2027-03-31")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["insurance"], "101.13")
        self.assertEqual(response.json()["patientDue"], "173.12")

    def test_the_desk_voids_an_issued_invoice(self):
        response = self.post_as(self.login("admin@clinic.test", "admin-pass-1"), f"/api/invoices/{self.bens_invoice}/void")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["status"], "VOID")

    def test_a_voided_invoice_leaves_the_revenue_report(self):
        desk = self.login("admin@clinic.test", "admin-pass-1")
        self.assertEqual(self.post_as(desk, "/api/invoices/2/void").status_code, 200)
        response = self.get_as(desk, "/api/reports/revenue?from=2027-03-01&to=2027-03-31")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["invoices"], 3)

    def test_a_patient_lists_their_invoices_newest_first(self):
        billed = self.post_as(self.login("tomas.lindqvist@clinic.test", "doctor-pass-1"), "/api/invoices",
                              {"appointmentId": 7,
                               "lines": [{"description": "Skin check", "quantity": 1, "unitPrice": "120.00"}]})
        self.assertEqual(billed.status_code, 201)
        response = self.get_as(self.login("ana.silva@clinic.test", "patient-pass-1"), "/api/invoices/mine")
        self.assertEqual(response.status_code, 200)
        invoices = response.json()
        self.assertEqual(len(invoices), 2)
        self.assertEqual(invoices[0]["appointmentId"], 7)
        self.assertEqual(invoices[0]["status"], "DRAFT")
        self.assertEqual(invoices[1]["number"], "INV-2027-00001")

    def test_a_patient_with_no_invoices_gets_an_empty_list(self):
        response = self.get_as(self.login("elena.rossi@clinic.test", "patient-pass-1"), "/api/invoices/mine")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json(), [])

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
