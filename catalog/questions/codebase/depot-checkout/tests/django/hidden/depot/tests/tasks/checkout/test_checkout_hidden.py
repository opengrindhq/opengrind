"""More checkout cases, against the seed data in the README. The clock is fixed at Monday 15 March 2027, 09:00 UTC.
Products: 1 mug, 3 cutting board, 4 desk lamp, 5 notebook, 6 pen."""
from depot.tests.tasks.checkout.helpers import CheckoutTestCase


class CheckoutHiddenTest(CheckoutTestCase):

    def test_a_big_order_uses_every_shelf_it_needs(self):
        response = self.checkout(self.customer("june.park@mail.test"), (1, 30))
        self.assertEqual(response.status_code, 201)
        shelves = self.stock(1)
        self.assertEqual(shelves[0]["reserved"], 30)
        self.assertEqual(shelves[1]["locationCode"], "B-02")
        self.assertEqual(shelves[1]["reserved"], 4)

    def test_a_products_availability_leaves_out_held_stock(self):
        response = self.client.get("/api/products/4")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["available"], 1)

    def test_two_lines_of_one_product_count_together(self):
        response = self.checkout(self.customer("marco.diaz@mail.test"), (4, 1), (4, 1))
        self.assertEqual(response.status_code, 409)

    def test_a_zero_quantity_among_good_lines_is_rejected(self):
        response = self.checkout(self.customer("june.park@mail.test"), (5, 2), (6, 0))
        self.assertEqual(response.status_code, 400)

    def test_a_negative_quantity_is_rejected(self):
        response = self.checkout(self.customer("june.park@mail.test"), (1, -1))
        self.assertEqual(response.status_code, 400)

    def test_a_cancelled_order_gives_its_stock_back(self):
        self.assertEqual(self.post_as(self.customer("june.park@mail.test"), "/api/orders/13/cancel").status_code, 200)
        response = self.checkout(self.customer("marco.diaz@mail.test"), (4, 3))
        self.assertEqual(response.status_code, 201)

    def test_an_unknown_product_is_refused(self):
        response = self.checkout(self.customer("june.park@mail.test"), (99, 1))
        self.assertEqual(response.status_code, 400)

    def test_a_split_order_is_picked_from_both_shelves(self):
        marco = self.customer("marco.diaz@mail.test")
        response = self.checkout(marco, (3, 7))
        self.assertEqual(response.status_code, 201)
        order_id = response.json()["id"]
        paid = self.post_as(marco, f"/api/orders/{order_id}/pay", {"paymentReference": "PAY-77"})
        self.assertEqual(paid.status_code, 200)
        picked = self.post_as(self.login("lena.brandt@depot.test", "picker-pass-1"), f"/api/orders/{order_id}/pick")
        self.assertEqual(picked.status_code, 200)
        shelves = self.stock(3)
        self.assertEqual((shelves[0]["onHand"], shelves[0]["reserved"]), (0, 0))
        self.assertEqual((shelves[1]["onHand"], shelves[1]["reserved"]), (3, 0))
