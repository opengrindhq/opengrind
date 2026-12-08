"""More searches, categories and pages, against the seed data in the README."""
from depot.tests.tasks.search.helpers import SearchTestCase


class SearchHiddenTest(SearchTestCase):

    def test_a_sku_search_total_matches_its_items(self):
        page = self.read("/api/products?q=KIT-&size=2")
        self.assertEqual(page["total"], 3)
        self.assertEqual(self.names(page), ["Kettle, 1.5 litres", "Oak cutting board"])

    def test_the_second_page_of_a_category_carries_on(self):
        page = self.read("/api/products?category=1&size=1&page=2")
        self.assertEqual(page["total"], 3)
        self.assertEqual(self.names(page), ["Oak cutting board"])

    def test_a_category_search_counts_only_that_category(self):
        page = self.read("/api/products?category=3&q=te&size=1")
        self.assertEqual(page["total"], 2)
        self.assertEqual(self.names(page), ["Steel water bottle"])

    def test_a_searched_product_shows_how_many_are_left(self):
        items = self.read("/api/products?q=tent")["items"]
        self.assertEqual(len(items), 1)
        self.assertEqual(items[0]["available"], 1)

    def test_a_kitchen_page_shows_each_products_own_stock(self):
        items = self.read("/api/products?category=1")["items"]
        self.assertEqual([item["available"] for item in items], [7, 10, 36])

    def test_a_name_search_ignores_case(self):
        self.assertEqual(self.names(self.read("/api/products?q=MUG")), ["Stoneware mug"])

    def test_a_page_past_the_end_is_empty(self):
        page = self.read("/api/products?page=3&size=4")
        self.assertEqual(page["total"], 8)
        self.assertEqual(page["items"], [])

    def test_a_page_of_products_takes_a_handful_of_queries(self):
        self.assertLessEqual(self.queries_for("/api/products?size=20"), 5)
