"""More stock corrections and stock lists, against the seed data in the README. The clock is fixed at Monday
15 March 2027, 09:00 UTC."""
from depot.tests.tasks.stock.helpers import StockTestCase


class StockHiddenTest(StockTestCase):

    def test_a_write_off_is_taken_off_the_shelf(self):
        response = self.correct(self.manager(), 1, 1, -3)
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["onHand"], 27)
        self.assertEqual(response.json()["available"], 23)

    def test_writing_off_down_to_what_is_held_is_allowed(self):
        response = self.correct(self.manager(), 4, 2, -1)
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["onHand"], 2)
        self.assertEqual(response.json()["reserved"], 2)
        self.assertEqual(response.json()["available"], 0)

    def test_the_kettle_held_for_a_paid_order_cannot_be_written_off(self):
        self.assertEqual(self.correct(self.manager(), 2, 1, -8).status_code, 409)
        kettle = next(s for s in self.whole_list() if s["sku"] == "KIT-KTL-02")
        self.assertEqual(kettle["onHand"], 8)

    def test_each_shelf_row_names_its_product(self):
        response = self.get_as(self.manager(), "/api/stock?productId=1")
        self.assertEqual(response.status_code, 200)
        self.assertEqual([(s["productId"], s["sku"], s["locationCode"]) for s in response.json()],
                         [(1, "KIT-MUG-01", "A-01"), (1, "KIT-MUG-01", "B-02")])

    def test_a_correction_on_an_empty_shelf_cannot_go_below_zero(self):
        self.assertEqual(self.correct(self.manager(), 6, 3, -1).status_code, 409)

    def test_an_unknown_product_is_a_bad_request(self):
        response = self.correct(self.manager(), 99, 3, 5)
        self.assertEqual(response.status_code, 400)
        self.assertEqual(response.json()["error"], "productId: no product 99")

    def test_a_zero_correction_is_refused(self):
        response = self.correct(self.manager(), 5, 3, 0)
        self.assertEqual(response.status_code, 400)
        self.assertEqual(response.json()["error"], "delta: must not be 0")
