"""More picking cases, against the seed data in the README. The clock is fixed at Monday 15 March 2027, 09:00 UTC."""
from depot.tests.tasks.picking.helpers import PickingTestCase


class PickingHiddenTest(PickingTestCase):

    def test_a_customer_cannot_ship_an_order(self):
        response = self.ship(self.customer("aisha.bello@mail.test"), 7, "standard", "TRK-1007")
        self.assertEqual(response.status_code, 403)

    def test_a_shipment_without_a_tracking_code_is_refused(self):
        response = self.post_as(self.picker(), "/api/orders/7/ship", {"carrier": "standard"})
        self.assertEqual(response.status_code, 400)

    def test_a_blank_tracking_code_leaves_the_order_picked(self):
        self.assertEqual(self.ship(self.picker(), 7, "standard", "   ").status_code, 400)
        self.assertEqual(self.status_of(7), "PICKED")

    def test_a_split_order_is_taken_off_both_shelves(self):
        order_id = self.place_and_pay(self.customer("aisha.bello@mail.test"), (3, 7))
        self.assertEqual(self.pick(self.picker(), order_id).status_code, 200)
        boards = [(s["locationCode"], s["onHand"], s["reserved"]) for s in self.shelves(3)]
        self.assertEqual(boards, [("B-02", 0, 0), ("C-01", 3, 0)])

    def test_a_shipped_order_reads_back_its_tracking_code(self):
        self.assertEqual(self.ship(self.picker(), 7, "express", "TRK-7007").status_code, 200)
        response = self.get_as(self.customer("aisha.bello@mail.test"), "/api/orders/7")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["carrier"], "express")
        self.assertEqual(response.json()["trackingCode"], "TRK-7007")

    def test_the_queue_shows_who_ordered_and_when_they_paid(self):
        response = self.queue(self.picker())
        self.assertEqual(response.status_code, 200)
        first = response.json()[0]
        self.assertEqual(first["number"], "D-1008")
        self.assertEqual(first["customerName"], "Tom Weber")
        self.assertEqual(first["paidAt"], "2027-03-12T14:05:00Z")

    def test_a_manager_reads_the_queue_too(self):
        response = self.queue(self.manager())
        self.assertEqual(response.status_code, 200)
        self.assertEqual(len(response.json()), 4)
