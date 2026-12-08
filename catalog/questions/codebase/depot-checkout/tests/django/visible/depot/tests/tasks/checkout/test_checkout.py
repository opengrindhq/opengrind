"""Placing orders over HTTP, against the seed data in the README. The clock is fixed at Monday 15 March 2027, 09:00
UTC. Products: 1 mug, 3 cutting board, 4 desk lamp, 5 notebook, 8 tent."""
from depot.tests.tasks.checkout.helpers import CheckoutTestCase


class CheckoutTest(CheckoutTestCase):

    def test_a_checkout_holds_the_stock_for_thirty_minutes(self):
        response = self.checkout(self.customer("june.park@mail.test"), (1, 2))
        self.assertEqual(response.status_code, 201)
        order = response.json()
        self.assertEqual(order["status"], "RESERVED")
        self.assertEqual(order["reservedUntil"], "2027-03-15T09:30:00Z")
        self.assertEqual(order["subtotalCents"], 2400)
        self.assertEqual(order["shippingCents"], 495)
        self.assertEqual(order["totalCents"], 2895)
        shelves = self.stock(1)
        self.assertEqual(shelves[0]["locationCode"], "A-01")
        self.assertEqual(shelves[0]["reserved"], 6)

    def test_stock_held_for_another_order_is_not_sold_again(self):
        response = self.checkout(self.customer("marco.diaz@mail.test"), (4, 2))
        self.assertEqual(response.status_code, 409)

    def test_an_order_bigger_than_one_shelf_takes_from_the_next(self):
        response = self.checkout(self.customer("marco.diaz@mail.test"), (3, 7))
        self.assertEqual(response.status_code, 201)
        shelves = self.stock(3)
        self.assertEqual(shelves[0]["locationCode"], "B-02")
        self.assertEqual(shelves[0]["reserved"], 4)
        self.assertEqual(shelves[1]["locationCode"], "C-01")
        self.assertEqual(shelves[1]["reserved"], 3)

    def test_a_line_with_no_quantity_is_rejected(self):
        response = self.checkout(self.customer("june.park@mail.test"), (1, 0))
        self.assertEqual(response.status_code, 400)

    def test_an_order_for_more_than_is_left_is_refused(self):
        response = self.checkout(self.customer("june.park@mail.test"), (8, 3))
        self.assertEqual(response.status_code, 409)

    def test_shipping_is_free_from_fifty(self):
        response = self.checkout(self.customer("june.park@mail.test"), (5, 4), (1, 2))
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["subtotalCents"], 5000)
        self.assertEqual(response.json()["shippingCents"], 0)
        self.assertEqual(response.json()["totalCents"], 5000)
