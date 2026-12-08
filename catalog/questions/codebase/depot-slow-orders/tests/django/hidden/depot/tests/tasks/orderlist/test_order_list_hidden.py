"""More cases of the orders lists, against the seed data in the README. The seed has sixteen orders, D-1001 to
D-1016; newest first they start D-1013, D-1014, D-1016."""
from depot.tests.tasks.orderlist.helpers import OrderListTestCase


class OrderListHiddenTest(OrderListTestCase):

    def test_a_small_page_and_a_large_page_take_the_same_queries(self):
        token = self.manager()
        large = self.queries_for(token, "/api/orders?size=12")
        small = self.queries_for(token, "/api/orders?page=8&size=2")
        self.assertEqual(large, small, "queries for 12 orders, against 2")

    def test_a_customers_own_list_takes_a_handful_of_queries(self):
        token = self.login("june.park@mail.test", "customer-pass-1")
        self.assertLessEqual(self.queries_for(token, "/api/orders/mine"), 6)

    def test_every_orders_item_count_matches_its_lines(self):
        for order in self.read(self.manager(), "/api/orders?size=20")["items"]:
            self.assertEqual(order["itemCount"], sum(line["quantity"] for line in order["lines"]), order["number"])

    def test_a_customers_own_orders_count_their_units(self):
        first = self.read(self.login("june.park@mail.test", "customer-pass-1"), "/api/orders/mine")["items"][0]
        self.assertEqual(first["number"], "D-1013")
        self.assertEqual(first["itemCount"], 2)

    def test_the_second_page_carries_on_from_the_first(self):
        page = self.read(self.manager(), "/api/orders?page=2&size=5")
        self.assertEqual(page["page"], 2)
        self.assertEqual(len(page["items"]), 5)
        self.assertEqual(page["items"][0]["number"], "D-1008")

    def test_a_page_past_the_end_is_empty(self):
        page = self.read(self.manager(), "/api/orders?page=5&size=5")
        self.assertEqual(page["total"], 16)
        self.assertEqual(page["items"], [])

    def test_pickers_can_read_the_list(self):
        page = self.read(self.login("lena.brandt@depot.test", "picker-pass-1"), "/api/orders?status=PICKED")
        self.assertEqual(page["total"], 1)
        self.assertEqual(page["items"][0]["number"], "D-1007")
