"""More hold, payment and cancelling cases, against the seed data in the README. The clock is fixed at Monday
15 March 2027, 09:00 UTC."""
from depot.tests.tasks.holds.helpers import HoldsTestCase


class HoldsHiddenTest(HoldsTestCase):

    def test_the_release_count_is_the_orders_it_expired(self):
        fresh = self.place_order(self.customer("tom.weber@mail.test"), (6, 1))
        response = self.release_now()
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["released"], 1)
        self.assertEqual(self.status_of(fresh), "RESERVED")
        self.assertEqual(self.status_of(13), "RESERVED")

    def test_a_refused_payment_is_not_in_the_days_sales(self):
        self.pay(self.customer("marco.diaz@mail.test"), 14)
        sales = self.todays_sales()
        self.assertEqual(sales["orders"], 0)
        self.assertEqual(sales["revenueCents"], 0)

    def test_a_manager_cancels_a_paid_order_and_it_is_refunded(self):
        response = self.cancel(self.manager(), 10)
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["status"], "CANCELLED")
        self.assertEqual(self.todays_sales()["refundsCents"], 3495)

    def test_cancelling_an_unpaid_order_refunds_nothing(self):
        self.assertEqual(self.cancel(self.customer("june.park@mail.test"), 13).status_code, 200)
        self.assertEqual(self.todays_sales()["refundsCents"], 0)
        self.assertEqual(self.client.get("/api/products/4").json()["available"], 3)

    def test_a_split_hold_is_freed_from_both_shelves(self):
        token = self.customer("aisha.bello@mail.test")
        order_id = self.place_order(token, (3, 7))
        self.assertEqual(self.cancel(token, order_id).status_code, 200)
        boards = [(s["locationCode"], s["onHand"], s["reserved"]) for s in self.shelves(3)]
        self.assertEqual(boards, [("B-02", 4, 0), ("C-01", 6, 0)])

    def test_release_now_leaves_running_holds_alone(self):
        self.release_now()
        response = self.get_as(self.manager(), "/api/orders/13")
        self.assertEqual(response.json()["status"], "RESERVED")
        self.assertEqual(response.json()["reservedUntil"], "2027-03-15T09:20:00Z")

    def test_a_new_orders_hold_can_be_paid_at_once(self):
        token = self.customer("tom.weber@mail.test")
        order_id = self.place_order(token, (5, 2))
        response = self.pay(token, order_id)
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["status"], "PAID")

    def test_a_customer_cannot_cancel_another_customers_order(self):
        self.assertEqual(self.cancel(self.customer("marco.diaz@mail.test"), 9).status_code, 403)
        self.assertEqual(self.status_of(9), "PAID")
