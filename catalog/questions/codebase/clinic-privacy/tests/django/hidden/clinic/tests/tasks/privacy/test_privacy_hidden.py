import base64

from clinic.tests.base import ClinicTestCase


class PrivacyHiddenTest(ClinicTestCase):

    def test_a_changed_role_cannot_run_the_reminders(self):
        forged = self.tampered(self.login("ana.silva@clinic.test", "patient-pass-1"),
                               lambda p: p.replace(":PATIENT:", ":ADMIN:"))
        response = self.client.generic("POST", "/api/admin/reminders/run", headers=self.auth(forged))
        self.assertEqual(response.status_code, 401)

    def test_a_token_for_another_user_is_refused(self):
        forged = self.tampered(self.login("ana.silva@clinic.test", "patient-pass-1"), lambda p: "7" + p[p.index(":"):])
        self.assertEqual(self.get_as(forged, "/api/me").status_code, 401)

    def test_a_patient_cannot_read_another_patients_attendance(self):
        response = self.get_as(self.login("ben.carter@clinic.test", "patient-pass-1"), "/api/patients/1/attendance")
        self.assertEqual(response.status_code, 403)

    def test_the_desk_sees_each_doctors_own_day(self):
        response = self.get_as(self.login("admin@clinic.test", "admin-pass-1"),
                               "/api/doctors/2/appointments?date=2027-03-01")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(len(response.json()), 1)
        self.assertEqual(response.json()[0]["id"], 3)

    def test_another_doctor_cannot_read_the_day_list(self):
        response = self.get_as(self.login("tomas.lindqvist@clinic.test", "doctor-pass-1"),
                               "/api/doctors/1/appointments?date=2027-03-01")
        self.assertEqual(response.status_code, 403)

    def test_free_slots_still_leave_out_booked_ones(self):
        response = self.client.get("/api/doctors/1/slots?date=2027-03-17")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["slots"][0]["startsAt"], "2027-03-17T09:30:00")

    def test_a_cover_over_a_hundred_is_rejected(self):
        response = self.put_as(self.login("admin@clinic.test", "admin-pass-1"), "/api/admin/patients/2/insurance",
                               {"insurer": "Harbor Mutual", "coverPercent": 120})
        self.assertEqual(response.status_code, 400)

    def test_old_invoices_keep_their_amounts(self):
        desk = self.login("admin@clinic.test", "admin-pass-1")
        changed = self.put_as(desk, "/api/admin/patients/1/insurance", {"insurer": "Harbor Mutual", "coverPercent": 10})
        self.assertEqual(changed.status_code, 200)
        invoice = self.get_as(desk, "/api/invoices/1")
        self.assertEqual(invoice.status_code, 200)
        self.assertEqual(invoice.json()["insuranceShare"], "64.00")

    def test_a_new_invoice_uses_the_new_cover(self):
        changed = self.put_as(self.login("admin@clinic.test", "admin-pass-1"), "/api/admin/patients/2/insurance",
                              {"insurer": "Harbor Mutual", "coverPercent": 50})
        self.assertEqual(changed.status_code, 200)
        billed = self.client.post("/api/invoices",
                                  {"appointmentId": 2,
                                   "lines": [{"description": "Consultation", "quantity": 1, "unitPrice": "80.00"}]},
                                  content_type="application/json",
                                  headers=self.auth(self.login("maya.okafor@clinic.test", "doctor-pass-1")))
        self.assertEqual(billed.status_code, 201)
        self.assertEqual(billed.json()["insuranceShare"], "40.00")
        self.assertEqual(billed.json()["patientDue"], "40.00")

    def test_insurance_for_an_unknown_patient_is_not_found(self):
        response = self.put_as(self.login("admin@clinic.test", "admin-pass-1"), "/api/admin/patients/99/insurance",
                               {"insurer": "Harbor Mutual", "coverPercent": 50})
        self.assertEqual(response.status_code, 404)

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
