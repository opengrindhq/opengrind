"""The shop window's product list over HTTP, against the seed data in the README. Anyone may read it, so these tests
send no token. Eight products are on sale: three in Kitchen (1), three in Desk (2) and two in Outdoor (3); the camping
lantern is no longer sold. The clock is fixed at Monday 15 March 2027, 09:00 UTC."""
from depot.tests.tasks.search.helpers import SearchTestCase


class SearchTest(SearchTestCase):

    def test_a_partial_sku_finds_its_products(self):
        page = self.read("/api/products?q=KIT-")
        self.assertEqual(self.names(page), ["Kettle, 1.5 litres", "Oak cutting board", "Stoneware mug"])

    def test_a_sku_search_ignores_case(self):
        page = self.read("/api/products?q=dsk-lmp")
        self.assertEqual(len(page["items"]), 1)
        self.assertEqual(page["items"][0]["sku"], "DSK-LMP-01")

    def test_a_category_page_counts_only_that_category(self):
        page = self.read("/api/products?category=2&size=2")
        self.assertEqual(page["total"], 3)
        self.assertEqual(self.names(page), ["Desk lamp", "Dot-grid notebook"])

    def test_each_product_shows_how_many_are_left(self):
        items = self.read("/api/products")["items"]
        self.assertEqual(items[0]["name"], "Desk lamp")
        self.assertEqual(items[0]["available"], 1)
        self.assertEqual(items[1]["available"], 47)
        self.assertEqual(items[2]["available"], 12)

    def test_the_products_are_listed_by_name(self):
        page = self.read("/api/products")
        self.assertEqual(page["total"], 8)
        self.assertEqual(self.names(page)[:3], ["Desk lamp", "Dot-grid notebook", "Fountain pen"])

    def test_a_product_no_longer_sold_is_not_listed(self):
        page = self.read("/api/products?q=lantern")
        self.assertEqual(page["total"], 0)
        self.assertEqual(page["items"], [])
