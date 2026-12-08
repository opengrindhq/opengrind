from clinic.tests.base import ClinicTestCase


class InvoiceTotalsHiddenTest(ClinicTestCase):

    def test_the_insurance_share_is_rounded_half_up(self):
        response = self.invoice(self.admin(), {"appointmentId": 3, "lines": [
            {"description": "Consultation", "quantity": 1, "unitPrice": "27.33"}]})
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["insuranceShare"], "13.67")
        self.assertEqual(response.json()["patientDue"], "13.66")

    def test_a_big_discount_comes_off_before_the_insurers_share(self):
        response = self.invoice(self.admin(), {"appointmentId": 11, "discountPercent": 20, "lines": [
            {"description": "Allergy panel", "quantity": 1, "unitPrice": "90.00"},
            {"description": "Test strip", "quantity": 3, "unitPrice": "4.15"}]})
        self.assertEqual(response.status_code, 201)
        body = response.json()
        self.assertEqual(body["subtotal"], "102.45")
        self.assertEqual(body["discount"], "20.49")
        self.assertEqual(body["insuranceShare"], "65.57")
        self.assertEqual(body["patientDue"], "16.39")

    def test_a_saved_invoice_reads_back_the_same(self):
        token = self.admin()
        created = self.invoice(token, {"appointmentId": 2, "discountPercent": 15, "lines": [
            {"description": "Consultation", "quantity": 1, "unitPrice": "45.50"}]})
        self.assertEqual(created.status_code, 201)
        response = self.client.get(f"/api/invoices/{created.json()['id']}", headers=self.auth(token))
        self.assertEqual(response.status_code, 200)
        body = response.json()
        self.assertEqual(body["lines"][0]["amount"], "45.50")
        self.assertEqual(body["discount"], "6.83")
        self.assertEqual(body["patientDue"], "38.67")

    def test_a_negative_price_is_rejected(self):
        response = self.invoice(self.admin(), {"appointmentId": 2, "lines": [
            {"description": "Consultation", "quantity": 1, "unitPrice": "80.00"},
            {"description": "Refund", "quantity": 1, "unitPrice": "-20.00"}]})
        self.assertEqual(response.status_code, 400)
        self.assertEqual(response.json()["error"], "lines[1].unitPrice: must be greater than or equal to 0.00")

    def test_a_line_without_a_description_is_rejected(self):
        response = self.invoice(self.admin(), {"appointmentId": 2, "lines": [
            {"description": " ", "quantity": 1, "unitPrice": "80.00"}]})
        self.assertEqual(response.status_code, 400)

    def test_a_discount_over_fifty_is_rejected(self):
        response = self.invoice(self.admin(), {"appointmentId": 2, "discountPercent": 60, "lines": [
            {"description": "Consultation", "quantity": 1, "unitPrice": "80.00"}]})
        self.assertEqual(response.status_code, 400)

    def test_an_invoice_needs_a_line(self):
        response = self.invoice(self.admin(), {"appointmentId": 2, "lines": []})
        self.assertEqual(response.status_code, 400)

    def test_another_patient_cannot_read_the_invoice(self):
        response = self.client.get("/api/invoices/3",
                                   headers=self.auth(self.login("ana.silva@clinic.test", "patient-pass-1")))
        self.assertEqual(response.status_code, 403)
        response = self.client.get("/api/invoices/3",
                                   headers=self.auth(self.login("farid.haddad@clinic.test", "patient-pass-1")))
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["insuranceShare"], "37.13")

    def invoice(self, token, body):
        return self.client.post("/api/invoices", body, content_type="application/json", headers=self.auth(token))

    @staticmethod
    def auth(token):
        return {"Authorization": "Bearer " + token}

    def login(self, email, password):
        response = self.client.post("/api/auth/login", {"email": email, "password": password},
                                    content_type="application/json")
        self.assertEqual(response.status_code, 200)
        return response.json()["token"]

    def admin(self):
        return self.login("admin@clinic.test", "admin-pass-1")
