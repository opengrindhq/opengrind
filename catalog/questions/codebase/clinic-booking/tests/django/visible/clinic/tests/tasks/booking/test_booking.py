"""Booking appointments, over HTTP. The clinic's clock is fixed at Monday 15 March 2027, 09:00 clinic time (see
clinic/tests/base.py). Dr Okafor (doctor 1) sees patients Monday to Friday, 09:00-12:00, in 30-minute slots."""
import uuid

from clinic.tests.base import ClinicTestCase

OKAFOR = 1


class BookingTest(ClinicTestCase):

    def test_booking_the_slot_right_after_another_succeeds(self):
        self.assertEqual(self.book(self.new_patient(), OKAFOR, "2027-03-16T10:00:00").status_code, 201)
        response = self.book(self.new_patient(), OKAFOR, "2027-03-16T10:30:00")
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["startsAt"], "2027-03-16T10:30:00")
        self.assertEqual(response.json()["endsAt"], "2027-03-16T11:00:00")

    def test_the_same_slot_cannot_be_booked_twice(self):
        self.assertEqual(self.book(self.new_patient(), OKAFOR, "2027-03-16T10:00:00").status_code, 201)
        response = self.book(self.new_patient(), OKAFOR, "2027-03-16T10:00:00")
        self.assertEqual(response.status_code, 409)
        self.assertEqual(response.json()["error"], "that time is already taken")

    def test_booking_later_today_succeeds(self):
        response = self.book(self.new_patient(), OKAFOR, "2027-03-15T11:00:00")
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["status"], "BOOKED")
        self.assertEqual(response.json()["doctorName"], "Dr Maya Okafor")

    def test_booking_in_the_past_is_rejected(self):
        response = self.book(self.new_patient(), OKAFOR, "2027-03-12T10:00:00")
        self.assertEqual(response.status_code, 400)
        self.assertIn("past", response.json()["error"])

    def test_my_appointments_come_earliest_first_one_page_at_a_time(self):
        me = self.new_patient()
        self.assertEqual(self.book(me, OKAFOR, "2027-03-18T09:00:00").status_code, 201)
        self.assertEqual(self.book(me, OKAFOR, "2027-03-16T11:00:00").status_code, 201)
        self.assertEqual(self.book(me, OKAFOR, "2027-03-17T10:00:00").status_code, 201)

        response = self.client.get("/api/appointments/mine?page=1&size=2", headers={"Authorization": "Bearer " + me})
        self.assertEqual(response.status_code, 200)
        body = response.json()
        self.assertEqual(body["page"], 1)
        self.assertEqual(body["total"], 3)
        self.assertEqual(len(body["items"]), 2)
        self.assertEqual(body["items"][0]["startsAt"], "2027-03-16T11:00:00")
        self.assertEqual(body["items"][1]["startsAt"], "2027-03-17T10:00:00")

    def book(self, token, doctor_id, starts_at):
        return self.client.post("/api/appointments", {"doctorId": doctor_id, "startsAt": starts_at, "reason": "Check-up"},
                                content_type="application/json", headers={"Authorization": "Bearer " + token})

    def new_patient(self):
        """Signs up a new patient and returns their token."""
        email = f"p-{uuid.uuid4()}@example.test"
        account = {"email": email, "password": "long-enough-1", "fullName": "Test Patient"}
        self.assertEqual(self.client.post("/api/auth/register", account, content_type="application/json").status_code, 201)
        login = self.client.post("/api/auth/login", {"email": email, "password": "long-enough-1"},
                                 content_type="application/json")
        self.assertEqual(login.status_code, 200)
        return login.json()["token"]
