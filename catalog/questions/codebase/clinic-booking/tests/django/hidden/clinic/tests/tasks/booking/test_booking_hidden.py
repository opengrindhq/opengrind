import uuid

from clinic.tests.base import ClinicTestCase

OKAFOR = 1


class BookingHiddenTest(ClinicTestCase):

    def test_booking_the_slot_right_before_another_succeeds(self):
        self.assertEqual(self.book(self.new_patient(), OKAFOR, "2027-03-16T10:30:00").status_code, 201)
        self.assertEqual(self.book(self.new_patient(), OKAFOR, "2027-03-16T10:00:00").status_code, 201)

    def test_rescheduling_next_to_another_booking_succeeds(self):
        self.assertEqual(self.book(self.new_patient(), OKAFOR, "2027-03-16T10:00:00").status_code, 201)
        me = self.new_patient()
        appointment_id = self.created_id(self.book(me, OKAFOR, "2027-03-16T11:30:00"))
        response = self.reschedule(me, appointment_id, "2027-03-16T10:30:00")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["startsAt"], "2027-03-16T10:30:00")

    def test_rescheduling_to_later_today_succeeds(self):
        me = self.new_patient()
        appointment_id = self.created_id(self.book(me, OKAFOR, "2027-03-16T10:00:00"))
        response = self.reschedule(me, appointment_id, "2027-03-15T11:30:00")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["startsAt"], "2027-03-15T11:30:00")

    def test_cancelling_exactly_a_day_ahead_is_not_late(self):
        me = self.new_patient()
        appointment_id = self.created_id(self.book(me, OKAFOR, "2027-03-16T09:00:00"))
        response = self.client.post(f"/api/appointments/{appointment_id}/cancel", headers=self.auth(me))
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["status"], "CANCELLED")
        self.assertIs(response.json()["lateCancellation"], False)

    def test_the_second_page_holds_the_rest(self):
        me = self.new_patient()
        self.assertEqual(self.book(me, OKAFOR, "2027-03-18T09:00:00").status_code, 201)
        self.assertEqual(self.book(me, OKAFOR, "2027-03-16T11:00:00").status_code, 201)
        self.assertEqual(self.book(me, OKAFOR, "2027-03-17T10:00:00").status_code, 201)
        response = self.client.get("/api/appointments/mine?page=2&size=2", headers=self.auth(me))
        self.assertEqual(response.status_code, 200)
        body = response.json()
        self.assertEqual(body["page"], 2)
        self.assertEqual(len(body["items"]), 1)
        self.assertEqual(body["items"][0]["startsAt"], "2027-03-18T09:00:00")

    def test_a_cancelled_booking_frees_its_slot(self):
        first = self.new_patient()
        appointment_id = self.created_id(self.book(first, OKAFOR, "2027-03-16T10:00:00"))
        self.assertEqual(self.client.post(f"/api/appointments/{appointment_id}/cancel",
                                          headers=self.auth(first)).status_code, 200)
        self.assertEqual(self.book(self.new_patient(), OKAFOR, "2027-03-16T10:00:00").status_code, 201)

    def test_a_time_between_slots_is_rejected(self):
        response = self.book(self.new_patient(), OKAFOR, "2027-03-16T10:10:00")
        self.assertEqual(response.status_code, 400)
        self.assertEqual(response.json()["error"], "startsAt: not one of the doctor's slots")

    def test_free_slots_leave_out_the_booked_one(self):
        self.assertEqual(self.book(self.new_patient(), OKAFOR, "2027-03-16T10:00:00").status_code, 201)
        response = self.client.get("/api/doctors/1/slots?date=2027-03-16")
        self.assertEqual(response.status_code, 200)
        slots = response.json()["slots"]
        self.assertEqual(len(slots), 5)
        self.assertEqual(slots[1]["startsAt"], "2027-03-16T09:30:00")
        self.assertEqual(slots[2]["startsAt"], "2027-03-16T10:30:00")

    def test_a_page_of_more_than_fifty_is_rejected(self):
        response = self.client.get("/api/appointments/mine?page=1&size=51", headers=self.auth(self.new_patient()))
        self.assertEqual(response.status_code, 400)

    def book(self, token, doctor_id, starts_at):
        return self.client.post("/api/appointments", {"doctorId": doctor_id, "startsAt": starts_at},
                                content_type="application/json", headers=self.auth(token))

    def reschedule(self, token, appointment_id, starts_at):
        return self.client.post(f"/api/appointments/{appointment_id}/reschedule", {"startsAt": starts_at},
                                content_type="application/json", headers=self.auth(token))

    def created_id(self, response):
        self.assertEqual(response.status_code, 201)
        return response.json()["id"]

    @staticmethod
    def auth(token):
        return {"Authorization": "Bearer " + token}

    def new_patient(self):
        email = f"p-{uuid.uuid4()}@example.test"
        account = {"email": email, "password": "long-enough-1", "fullName": "Test Patient"}
        self.assertEqual(self.client.post("/api/auth/register", account, content_type="application/json").status_code, 201)
        login = self.client.post("/api/auth/login", {"email": email, "password": "long-enough-1"},
                                 content_type="application/json")
        self.assertEqual(login.status_code, 200)
        return login.json()["token"]
