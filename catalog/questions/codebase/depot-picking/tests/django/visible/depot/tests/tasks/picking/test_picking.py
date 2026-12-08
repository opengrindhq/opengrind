"""The picking floor over HTTP, against the seed data in the README. D-1007 (id 7) is Aisha's, picked; D-1008 (id 8)
is Tom's, paid, one kettle held on A-01; D-1009 (id 9) is June's, paid; D-1013 (id 13) is June's, reserved. Lena
Brandt is a picker. Products: 2 kettle, 3 cutting board. The clock is fixed at Monday 15 March 2027, 09:00 UTC."""
from depot.tests.tasks.picking.helpers import PickingTestCase


class PickingTest(PickingTestCase):

    def test_a_customer_cannot_pick_an_order(self):
        self.assertEqual(self.pick(self.customer("june.park@mail.test"), 9).status_code, 403)

    def test_a_shipment_needs_a_tracking_code(self):
        self.assertEqual(self.ship(self.picker(), 7, "standard", "").status_code, 400)
        self.assertEqual(self.status_of(7), "PICKED")

    def test_picking_takes_the_units_off_the_shelf(self):
        self.assertEqual(self.pick(self.picker(), 8).status_code, 200)
        kettles = self.shelves(2)[0]
        self.assertEqual(kettles["locationCode"], "A-01")
        self.assertEqual(kettles["onHand"], 7)
        self.assertEqual(kettles["reserved"], 0)

    def test_shipping_records_the_carrier_and_tracking_code(self):
        response = self.ship(self.picker(), 7, "standard", "TRK-1007")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["status"], "SHIPPED")
        self.assertEqual(response.json()["carrier"], "standard")
        self.assertEqual(response.json()["trackingCode"], "TRK-1007")

    def test_a_picker_picks_a_paid_order(self):
        response = self.pick(self.picker(), 9)
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["status"], "PICKED")
        self.assertEqual(response.json()["pickedAt"], "2027-03-15T09:00:00Z")

    def test_an_unpaid_order_cannot_be_picked(self):
        self.assertEqual(self.pick(self.picker(), 13).status_code, 409)

    def test_a_customers_paid_order_goes_all_the_way_to_shipped(self):
        order_id = self.place_and_pay(self.customer("tom.weber@mail.test"), (5, 2))
        token = self.picker()
        self.assertEqual(self.pick(token, order_id).json()["status"], "PICKED")
        self.assertEqual(self.ship(token, order_id, "standard", "TRK-2001").json()["status"], "SHIPPED")
        self.assertEqual(self.status_of(order_id), "SHIPPED")

    def test_the_queue_lists_paid_orders_longest_paid_first(self):
        response = self.queue(self.picker())
        self.assertEqual(response.status_code, 200)
        self.assertEqual([t["number"] for t in response.json()], ["D-1008", "D-1009", "D-1010", "D-1016"])

    def test_each_ticket_shows_the_shelf_to_pick_from(self):
        response = self.queue(self.picker())
        self.assertEqual(response.status_code, 200)
        ticket = next(t for t in response.json() if t["number"] == "D-1008")
        self.assertEqual(ticket["orderId"], 8)
        self.assertEqual(ticket["picks"], [
            {"lineId": 12, "sku": "KIT-KTL-02", "name": "Kettle, 1.5 litres", "locationCode": "A-01", "quantity": 1},
        ])

    def test_a_line_held_on_two_shelves_has_two_picks(self):
        order_id = self.place_and_pay(self.customer("aisha.bello@mail.test"), (3, 7))
        response = self.queue(self.picker())
        self.assertEqual(response.status_code, 200)
        ticket = next(t for t in response.json() if t["orderId"] == order_id)
        self.assertEqual([(p["locationCode"], p["quantity"]) for p in ticket["picks"]], [("B-02", 4), ("C-01", 3)])

    def test_a_picked_order_leaves_the_queue(self):
        token = self.picker()
        self.assertEqual(self.pick(token, 8).status_code, 200)
        response = self.queue(token)
        self.assertEqual(response.status_code, 200)
        self.assertEqual([t["number"] for t in response.json()], ["D-1009", "D-1010", "D-1016"])

    def test_an_unpaid_order_is_not_in_the_queue(self):
        response = self.queue(self.picker())
        self.assertEqual(response.status_code, 200)
        self.assertFalse(any(t["orderId"] in (13, 14) for t in response.json()))

    def test_customers_cannot_read_the_picking_queue(self):
        self.assertEqual(self.queue(self.customer("june.park@mail.test")).status_code, 403)
