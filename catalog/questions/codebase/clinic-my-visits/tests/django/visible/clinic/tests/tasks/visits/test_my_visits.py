"""A patient's own list of visits, a page at a time, over HTTP. The clinic's clock is fixed at Monday 15 March 2027,
09:00 clinic time (see clinic/tests/base.py). Ana Silva has four visits in the README's seed table."""
import uuid

from clinic.tests.base import ClinicTestCase

OKAFOR = 1


class MyVisitsTest(ClinicTestCase):

    def test_visits_booked_out_of_order_are_listed_by_time(self):
        me = self.new_patient()
        self.assertEqual(self.book(me, OKAFOR, "2027-03-26T10:00:00").status_code, 201)
        self.assertEqual(self.book(me, OKAFOR, "2027-03-17T10:00:00").status_code, 201)
        response = self.mine(me)
        self.assertEqual(response.status_code, 200)
        self.assertEqual([a["startsAt"] for a in response.json()["items"]],
                         ["2027-03-17T10:00:00", "2027-03-26T10:00:00"])

    def test_the_total_counts_every_visit(self):
        response = self.mine(self.sign_in("ana.silva@clinic.test"), "?page=2&size=2")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["total"], 4)

    def test_a_page_holds_the_size_asked_for(self):
        response = self.mine(self.sign_in("ana.silva@clinic.test"), "?size=2")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(len(response.json()["items"]), 2)

    def test_a_patient_with_no_visits_gets_an_empty_page(self):
        response = self.mine(self.new_patient())
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["page"], 1)
        self.assertEqual(response.json()["total"], 0)
        self.assertEqual(response.json()["items"], [])

    def test_doctors_have_no_list_of_their_own(self):
        okafor = self.sign_in("maya.okafor@clinic.test", "doctor-pass-1")
        self.assertEqual(self.mine(okafor).status_code, 403)

    def test_page_zero_is_rejected(self):
        response = self.mine(self.sign_in("ana.silva@clinic.test"), "?page=0")
        self.assertEqual(response.status_code, 400)

    def mine(self, token, query=""):
        return self.client.get("/api/appointments/mine" + query, headers={"Authorization": "Bearer " + token})

    def book(self, token, doctor_id, starts_at):
        return self.client.post("/api/appointments", {"doctorId": doctor_id, "startsAt": starts_at, "reason": "Check-up"},
                                content_type="application/json", headers={"Authorization": "Bearer " + token})

    def sign_in(self, email, password="patient-pass-1"):
        login = self.client.post("/api/auth/login", {"email": email, "password": password}, content_type="application/json")
        self.assertEqual(login.status_code, 200)
        return login.json()["token"]

    def new_patient(self):
        """Signs up a new patient and returns their token."""
        email = f"p-{uuid.uuid4()}@example.test"
        account = {"email": email, "password": "long-enough-1", "fullName": "Test Patient"}
        self.assertEqual(self.client.post("/api/auth/register", account, content_type="application/json").status_code, 201)
        return self.sign_in(email, "long-enough-1")
