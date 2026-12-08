"""More checks on a patient's own list of visits. The clinic's clock is fixed at Monday 15 March 2027, 09:00 clinic
time. Ana Silva has four visits in the README's seed table."""
import uuid

from clinic.tests.base import ClinicTestCase

OKAFOR = 1


class MyVisitsHiddenTest(ClinicTestCase):

    def test_a_cancelled_visit_keeps_its_place_in_time(self):
        me = self.new_patient()
        self.assertEqual(self.book(me, OKAFOR, "2027-03-26T10:00:00").status_code, 201)
        self.assertEqual(self.book(me, OKAFOR, "2027-03-17T10:00:00").status_code, 201)
        monday = self.book(me, OKAFOR, "2027-03-22T10:00:00")
        self.assertEqual(monday.status_code, 201)
        cancel = self.client.post(f"/api/appointments/{monday.json()['id']}/cancel", headers={"Authorization": "Bearer " + me})
        self.assertEqual(cancel.status_code, 200)
        items = self.mine(me).json()["items"]
        self.assertEqual([[a["startsAt"], a["status"]] for a in items], [
            ["2027-03-17T10:00:00", "BOOKED"],
            ["2027-03-22T10:00:00", "CANCELLED"],
            ["2027-03-26T10:00:00", "BOOKED"],
        ])

    def test_the_total_is_the_same_on_every_page(self):
        response = self.mine(self.sign_in("ana.silva@clinic.test"), "?page=2&size=3")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["total"], 4)

    def test_a_size_over_fifty_is_rejected(self):
        response = self.mine(self.sign_in("ana.silva@clinic.test"), "?size=51")
        self.assertEqual(response.status_code, 400)

    def test_the_last_page_holds_what_is_left(self):
        response = self.mine(self.sign_in("ana.silva@clinic.test"), "?page=2&size=3")
        self.assertEqual(response.status_code, 200)
        self.assertEqual([a["id"] for a in response.json()["items"]], [18])

    def test_the_size_defaults_to_ten(self):
        me = self.new_patient()
        for day in ("2027-03-16", "2027-03-18"):
            for time in ("09:00", "09:30", "10:00", "10:30", "11:00", "11:30"):
                if day == "2027-03-18" and time == "11:30":
                    continue
                self.assertEqual(self.book(me, OKAFOR, f"{day}T{time}:00").status_code, 201)
        response = self.mine(me)
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["size"], 10)
        self.assertEqual(len(response.json()["items"]), 10)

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
