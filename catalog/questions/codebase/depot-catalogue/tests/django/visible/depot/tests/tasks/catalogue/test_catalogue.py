"""The catalogue over HTTP, against the seed data in the README. Managers add and change products; anyone reads the
categories and the products. Kitchen (1) has the mug, the kettle and the oak cutting board (3); Desk (2) the lamp, the
notebook and the pen; Outdoor (3) the bottle (7), the tent (8) and the lantern (9), which is no longer sold. The clock
is fixed at Monday 15 March 2027, 09:00 UTC."""
from depot.tests.tasks.catalogue.helpers import CatalogueTestCase


class CatalogueTest(CatalogueTestCase):

    def test_a_category_with_nothing_on_sale_stays_in_the_menu(self):
        manager = self.manager()
        self.assertEqual(self.put_product(manager, 7, "Steel water bottle", 1, 1500, True).status_code, 200)
        self.assertEqual(self.put_product(manager, 8, "Two-person tent", 1, 12900, True).status_code, 200)
        response = self.get_as(None, "/api/categories")
        self.assertEqual(response.status_code, 200)
        categories = response.json()
        self.assertEqual(len(categories), 3)
        self.assertEqual(categories[1]["name"], "Kitchen")
        self.assertEqual(categories[1]["productCount"], 5)
        self.assertEqual(categories[2]["name"], "Outdoor")
        self.assertEqual(categories[2]["productCount"], 0)

    def test_taking_a_product_off_sale_hides_it_from_the_shop(self):
        response = self.put_product(self.manager(), 3, "Oak cutting board", 1, 2450, False)
        self.assertEqual(response.status_code, 200)
        self.assertIs(response.json()["active"], False)
        self.assertEqual(self.get_as(None, "/api/products?category=1").json()["total"], 2)

    def test_adding_a_product_answers_created(self):
        response = self.post_as(self.manager(), "/api/products",
                                {"sku": "KIT-TPT-04", "name": "Teapot", "categoryId": 1, "priceCents": 2800})
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["sku"], "KIT-TPT-04")
        self.assertEqual(response.json()["available"], 0)

    def test_a_new_price_applies_to_new_orders_only(self):
        manager = self.manager()
        self.assertEqual(self.put_product(manager, 1, "Stoneware mug", 1, 1300, True).status_code, 200)
        self.assertEqual(self.get_as(manager, "/api/orders/9").json()["lines"][0]["unitPriceCents"], 1200)
        response = self.order(self.customer(), 1, 1)
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["lines"][0]["unitPriceCents"], 1300)

    def test_a_taken_sku_is_a_conflict(self):
        response = self.post_as(self.manager(), "/api/products",
                                {"sku": "KIT-MUG-01", "name": "Another mug", "categoryId": 1, "priceCents": 900})
        self.assertEqual(response.status_code, 409)

    def test_customers_cannot_edit_products(self):
        self.assertEqual(self.put_product(self.customer(), 1, "Stoneware mug", 1, 100, True).status_code, 403)
