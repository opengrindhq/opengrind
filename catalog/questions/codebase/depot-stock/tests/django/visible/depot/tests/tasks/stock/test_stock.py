"""Stock corrections and the stock list over HTTP, against the seed data in the README. Products: 1 mug, 2 kettle,
3 cutting board, 4 desk lamp, 5 notebook, 6 pen. Locations: 1 A-01, 2 A-02, 3 B-01, 4 B-02, 5 C-01. The clock is
fixed at Monday 15 March 2027, 09:00 UTC."""
from depot.tests.tasks.stock.helpers import StockTestCase


class StockTest(StockTestCase):

    def test_found_stock_is_added_to_the_shelf(self):
        response = self.correct(self.manager(), 5, 3, 5)
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["onHand"], 55)
        self.assertEqual(response.json()["reserved"], 3)
        self.assertEqual(response.json()["available"], 52)

    def test_a_correction_cannot_leave_less_than_is_held(self):
        response = self.correct(self.manager(), 4, 2, -2)
        self.assertEqual(response.status_code, 409)
        self.assertEqual(response.json()["error"], "only 1 of DSK-LMP-01 on A-02 are not held for orders")

    def test_one_products_stock_lists_only_its_shelves(self):
        response = self.get_as(self.manager(), "/api/stock?productId=3")
        self.assertEqual(response.status_code, 200)
        self.assertEqual([(s["sku"], s["locationCode"]) for s in response.json()],
                         [("KIT-BRD-03", "B-02"), ("KIT-BRD-03", "C-01")])

    def test_a_new_shelf_is_created_for_found_stock(self):
        response = self.correct(self.manager(), 6, 3, 4)
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["locationCode"], "B-01")
        self.assertEqual(response.json()["onHand"], 4)
        self.assertEqual(response.json()["reserved"], 0)

    def test_a_picker_cannot_correct_stock(self):
        self.assertEqual(self.correct(self.picker(), 5, 3, 5).status_code, 403)

    def test_the_whole_stock_list_is_by_sku_then_shelf(self):
        shelves = self.whole_list()
        self.assertEqual(len(shelves), 11)
        self.assertEqual(shelves[0]["sku"], "DSK-LMP-01")
        self.assertEqual(shelves[0]["locationCode"], "A-02")
