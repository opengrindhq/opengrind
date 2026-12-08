"""Billing a visit, over HTTP, against the seed data in the README. Appointment 2 is Ben Carter's (no insurance)
with Dr Okafor; 3 is Chloe Nguyen's (50% cover); 7 is Ana Silva's (80% cover). All three are completed and not yet
billed."""
from clinic.tests.base import ClinicTestCase


class InvoiceTotalsTest(ClinicTestCase):

    def test_a_visit_without_discount_or_insurance(self):
        okafor = self.login("maya.okafor@clinic.test", "doctor-pass-1")
        response = self.invoice(okafor, {"appointmentId": 2, "lines": [
            {"description": "Consultation", "quantity": 1, "unitPrice": "80.00"},
            {"description": "Blood test kit", "quantity": 2, "unitPrice": "12.50"}]})
        self.assertEqual(response.status_code, 201)
        body = response.json()
        self.assertEqual(body["status"], "DRAFT")
        self.assertEqual(body["lines"][1]["amount"], "25.00")
        self.assertEqual(body["subtotal"], "105.00")
        self.assertEqual(body["discount"], "0.00")
        self.assertEqual(body["insuranceShare"], "0.00")
        self.assertEqual(body["patientDue"], "105.00")

    def test_the_discount_is_rounded_to_the_nearest_cent(self):
        response = self.invoice(self.admin(), {"appointmentId": 2, "discountPercent": 15, "lines": [
            {"description": "Consultation", "quantity": 1, "unitPrice": "45.50"}]})
        self.assertEqual(response.status_code, 201)
        body = response.json()
        self.assertEqual(body["subtotal"], "45.50")
        self.assertEqual(body["discount"], "6.83")
        self.assertEqual(body["patientDue"], "38.67")

    def test_the_insurer_pays_its_share_of_what_is_left_after_the_discount(self):
        response = self.invoice(self.admin(), {"appointmentId": 7, "discountPercent": 10, "lines": [
            {"description": "Mole removal", "quantity": 1, "unitPrice": "200.00"}]})
        self.assertEqual(response.status_code, 201)
        body = response.json()
        self.assertEqual(body["discount"], "20.00")
        self.assertEqual(body["insuranceShare"], "144.00")
        self.assertEqual(body["patientDue"], "36.00")

    def test_a_line_with_no_quantity_is_rejected(self):
        response = self.invoice(self.admin(), {"appointmentId": 2, "lines": [
            {"description": "Consultation", "quantity": 0, "unitPrice": "80.00"}]})
        self.assertEqual(response.status_code, 400)
        self.assertEqual(response.json()["error"], "lines[0].quantity: must be greater than or equal to 1")

    def test_a_visit_that_has_not_happened_cannot_be_billed(self):
        response = self.invoice(self.admin(), {"appointmentId": 19, "lines": [
            {"description": "Consultation", "quantity": 1, "unitPrice": "80.00"}]})
        self.assertEqual(response.status_code, 409)
        self.assertEqual(response.json()["error"], "only a completed appointment can be invoiced")

    def test_a_visit_is_billed_once(self):
        response = self.invoice(self.admin(), {"appointmentId": 1, "lines": [
            {"description": "Consultation", "quantity": 1, "unitPrice": "80.00"}]})
        self.assertEqual(response.status_code, 409)
        self.assertEqual(response.json()["error"], "this appointment already has an invoice")

    def invoice(self, token, body):
        return self.client.post("/api/invoices", body, content_type="application/json",
                                headers={"Authorization": "Bearer " + token})

    def login(self, email, password):
        response = self.client.post("/api/auth/login", {"email": email, "password": password},
                                    content_type="application/json")
        self.assertEqual(response.status_code, 200)
        return response.json()["token"]

    def admin(self):
        return self.login("admin@clinic.test", "admin-pass-1")
