"""More return cases, against the seed data in the README. Return 1 is Tom's, for one of the two bottles on order
D-1005 (line 8), not yet received; return 2 is Marco's, refunded. Aisha's order D-1003 has three mugs at 1000 on
line 4; the mug costs 1200 now. The clock is fixed at Monday 15 March 2027, 09:00 UTC."""
from depot.tests.tasks.returns.helpers import ReturnsTestCase


class ReturnsHiddenTest(ReturnsTestCase):

    def test_the_returns_list_shows_requested_returns(self):
        response = self.get_as(self.manager(), "/api/returns?status=REQUESTED")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["total"], 1)
        self.assertEqual(response.json()["items"][0]["id"], 1)

    def test_a_picker_receiving_changes_nothing(self):
        self.post_as(self.picker(), "/api/returns/1/receive")
        response = self.get_as(self.manager(), "/api/returns/1")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["status"], "REQUESTED")

    def test_a_customer_cannot_receive_their_own_return(self):
        self.assertEqual(self.post_as(self.customer("tom.weber@mail.test"), "/api/returns/1/receive").status_code, 403)

    def test_a_customer_cannot_read_another_customers_return(self):
        self.assertEqual(self.get_as(self.customer("june.park@mail.test"), "/api/returns/1").status_code, 403)

    def test_damaged_goods_are_refunded_but_not_restocked(self):
        manager = self.manager()
        response = self.post_as(manager, "/api/returns/1/receive", {"lines": [{"lineId": 8, "resellable": False}]})
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["refundCents"], 1500)
        self.assertIs(response.json()["lines"][0]["resellable"], False)
        self.assertEqual(self.get_as(manager, "/api/stock?productId=7").json()[0]["onHand"], 25)

    def test_returning_the_whole_order_refunds_shipping(self):
        return_id = self.id_of(self.request_return(self.customer("june.park@mail.test"), 4, (6, 1), (7, 2)))
        response = self.post_as(self.manager(), f"/api/returns/{return_id}/receive")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["refundCents"], 4995)

    def test_part_of_a_line_is_refunded_at_the_price_paid(self):
        return_id = self.id_of(self.request_return(self.customer("aisha.bello@mail.test"), 3, (4, 1)))
        response = self.post_as(self.manager(), f"/api/returns/{return_id}/receive")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["refundCents"], 1000)

    def test_a_return_after_the_window_is_refused(self):
        response = self.request_return(self.customer("june.park@mail.test"), 1, (1, 1))
        self.assertEqual(response.status_code, 409)

    def test_a_line_cannot_be_returned_beyond_what_was_bought(self):
        aisha = self.customer("aisha.bello@mail.test")
        self.assertEqual(self.request_return(aisha, 3, (4, 2)).status_code, 201)
        self.assertEqual(self.request_return(aisha, 3, (4, 2)).status_code, 409)

    def test_a_rejected_item_can_be_returned_again(self):
        rejected = self.post_as(self.manager(), "/api/returns/1/reject", {"note": "Sent without the lid"})
        self.assertEqual(rejected.status_code, 200)
        response = self.request_return(self.customer("tom.weber@mail.test"), 5, (8, 2))
        self.assertEqual(response.status_code, 201)

    def test_rejecting_a_refunded_return_is_a_conflict(self):
        response = self.post_as(self.manager(), "/api/returns/2/reject", {"note": "Too late"})
        self.assertEqual(response.status_code, 409)

    def test_rejecting_an_unknown_return_is_not_found(self):
        response = self.post_as(self.manager(), "/api/returns/99/reject", {"note": "No such parcel"})
        self.assertEqual(response.status_code, 404)
        self.assertIn("error", response.json())

    def test_a_picker_cannot_reject_a_return(self):
        response = self.post_as(self.picker(), "/api/returns/1/reject", {"note": "No leak found"})
        self.assertEqual(response.status_code, 403)

    def test_a_reject_needs_a_note(self):
        response = self.post_as(self.manager(), "/api/returns/1/reject", {"note": " "})
        self.assertEqual(response.status_code, 400)
