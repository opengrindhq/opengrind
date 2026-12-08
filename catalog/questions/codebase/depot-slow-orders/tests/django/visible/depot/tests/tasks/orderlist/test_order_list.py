"""The warehouse's orders list over HTTP, against the seed data in the README. The seed has sixteen orders, D-1001 to
D-1016; newest first they start D-1013, D-1014, D-1016."""
from depot.tests.tasks.orderlist.helpers import OrderListTestCase


class OrderListTest(OrderListTestCase):

    def test_a_page_of_twelve_orders_takes_a_handful_of_queries(self):
        token = self.manager()
        self.assertLessEqual(self.queries_for(token, "/api/orders?size=12"), 6, "queries for a page of 12 orders")

    def test_an_orders_item_count_adds_up_its_units(self):
        items = self.read(self.manager(), "/api/orders?status=PAID")["items"]
        self.assertEqual(items[2]["number"], "D-1009")
        self.assertEqual(items[2]["itemCount"], 4)

    def test_the_orders_list_is_newest_first(self):
        page = self.read(self.manager(), "/api/orders?size=3")
        self.assertEqual(page["total"], 16)
        self.assertEqual([o["number"] for o in page["items"]], ["D-1013", "D-1014", "D-1016"])

    def test_each_order_in_the_list_shows_its_lines(self):
        first = self.read(self.manager(), "/api/orders?page=4&size=4")["items"][0]
        self.assertEqual(first["number"], "D-1003")
        self.assertEqual(first["customerName"], "Aisha Bello")
        self.assertEqual(first["totalCents"], 6900)
        self.assertEqual(first["lines"], [{"sku": "KIT-MUG-01", "quantity": 3}, {"sku": "KIT-KTL-02", "quantity": 1}])

    def test_filtering_by_status_lists_only_those_orders(self):
        page = self.read(self.manager(), "/api/orders?status=PAID")
        self.assertEqual(page["total"], 4)
        self.assertEqual(page["items"][0]["number"], "D-1016")
        self.assertEqual(page["items"][3]["number"], "D-1008")

    def test_customers_cannot_read_the_orders_list(self):
        response = self.get_as(self.login("june.park@mail.test", "customer-pass-1"), "/api/orders")
        self.assertEqual(response.status_code, 403)
