"""Holds, payment and cancelling over HTTP, against the seed data in the README. D-1009 (id 9) is June's paid order of
four mugs held on A-01; D-1013 (id 13) is June's, reserved until 09:20; D-1014 (id 14) is Marco's, reserved until
08:30; D-1007 (id 7) is Aisha's, picked. The clock is fixed at Monday 15 March 2027, 09:00 UTC."""
from depot.tests.tasks.holds.helpers import HoldsTestCase


class HoldsTest(HoldsTestCase):

    def test_release_now_expires_holds_that_ran_out(self):
        response = self.release_now()
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["released"], 1)
        self.assertEqual(self.status_of(14), "EXPIRED")

    def test_a_hold_that_ran_out_cannot_be_paid(self):
        response = self.pay(self.customer("marco.diaz@mail.test"), 14)
        self.assertEqual(response.status_code, 409)
        self.assertEqual(self.status_of(14), "RESERVED")

    def test_cancelling_a_paid_order_refunds_it(self):
        response = self.cancel(self.customer("june.park@mail.test"), 9)
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["status"], "CANCELLED")
        self.assertEqual(self.todays_sales()["refundsCents"], 5295)

    def test_cancelling_frees_the_held_stock(self):
        self.assertEqual(self.cancel(self.customer("june.park@mail.test"), 9).status_code, 200)
        mugs = self.shelves(1)
        self.assertEqual(mugs[0]["locationCode"], "A-01")
        self.assertEqual(mugs[0]["onHand"], 30)
        self.assertEqual(mugs[0]["reserved"], 0)

    def test_a_hold_still_running_can_be_paid(self):
        response = self.pay(self.customer("june.park@mail.test"), 13)
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["status"], "PAID")

    def test_a_picked_order_cannot_be_cancelled(self):
        self.assertEqual(self.cancel(self.customer("aisha.bello@mail.test"), 7).status_code, 409)
