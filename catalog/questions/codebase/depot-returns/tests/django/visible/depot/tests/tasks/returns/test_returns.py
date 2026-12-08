"""Returns over HTTP, against the seed data in the README. Return 1 is Tom's, for one of the two bottles on order
D-1005 (line 8), not yet received; return 2 is Marco's, refunded. Aisha's order D-1003 has three mugs at 1000 on
line 4; the mug costs 1200 now. The clock is fixed at Monday 15 March 2027, 09:00 UTC."""
from depot.tests.tasks.returns.helpers import ReturnsTestCase


class ReturnsTest(ReturnsTestCase):

    def test_a_picker_cannot_receive_a_return(self):
        self.assertEqual(self.post_as(self.picker(), "/api/returns/1/receive").status_code, 403)

    def test_the_returns_list_filters_by_status(self):
        response = self.get_as(self.manager(), "/api/returns?status=REFUNDED")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["total"], 1)
        self.assertEqual(response.json()["items"][0]["id"], 2)

    def test_a_refund_pays_back_the_price_paid(self):
        return_id = self.id_of(self.request_return(self.customer("aisha.bello@mail.test"), 3, (4, 2)))
        response = self.post_as(self.manager(), f"/api/returns/{return_id}/receive")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["status"], "REFUNDED")
        self.assertEqual(response.json()["refundCents"], 2000)

    def test_an_item_cannot_be_returned_twice(self):
        response = self.request_return(self.customer("tom.weber@mail.test"), 5, (8, 2))
        self.assertEqual(response.status_code, 409)

    def test_a_customer_reads_their_own_return(self):
        response = self.get_as(self.customer("tom.weber@mail.test"), "/api/returns/1")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["orderNumber"], "D-1005")
        self.assertEqual(response.json()["status"], "REQUESTED")

    def test_a_manager_receives_a_return_and_restocks_it(self):
        manager = self.manager()
        response = self.post_as(manager, "/api/returns/1/receive")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["status"], "REFUNDED")
        self.assertEqual(response.json()["refundCents"], 1500)
        self.assertIs(response.json()["lines"][0]["resellable"], True)
        shelves = self.get_as(manager, "/api/stock?productId=7").json()
        self.assertEqual(shelves[0]["locationCode"], "C-01")
        self.assertEqual(shelves[0]["onHand"], 26)

    def test_a_manager_rejects_a_return(self):
        response = self.post_as(self.manager(), "/api/returns/1/reject", {"note": "No leak found"})
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["id"], 1)
        self.assertEqual(response.json()["status"], "REJECTED")
        self.assertEqual(response.json()["note"], "No leak found")

    def test_a_rejected_return_cannot_be_received(self):
        manager = self.manager()
        self.assertEqual(self.post_as(manager, "/api/returns/1/reject", {"note": "No leak found"}).status_code, 200)
        self.assertEqual(self.post_as(manager, "/api/returns/1/receive").status_code, 409)
