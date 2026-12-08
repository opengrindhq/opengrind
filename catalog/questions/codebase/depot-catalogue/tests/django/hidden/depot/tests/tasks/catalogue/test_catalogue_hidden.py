"""More products and categories, against the seed data in the README."""
from depot.tests.tasks.catalogue.helpers import CatalogueTestCase


class CatalogueHiddenTest(CatalogueTestCase):

    def test_an_emptied_desk_category_shows_zero(self):
        manager = self.manager()
        self.assertEqual(self.put_product(manager, 4, "Desk lamp", 3, 3200, True).status_code, 200)
        self.assertEqual(self.put_product(manager, 5, "Dot-grid notebook", 3, 650, True).status_code, 200)
        self.assertEqual(self.put_product(manager, 6, "Fountain pen", 3, 1800, True).status_code, 200)
        categories = self.get_as(None, "/api/categories").json()
        self.assertEqual(len(categories), 3)
        self.assertEqual(categories[0]["name"], "Desk")
        self.assertEqual(categories[0]["productCount"], 0)
        self.assertEqual(categories[2]["productCount"], 5)

    def test_the_categories_count_products_on_sale(self):
        response = self.get_as(None, "/api/categories")
        self.assertEqual(response.status_code, 200)
        self.assertEqual([(c["name"], c["productCount"]) for c in response.json()],
                         [("Desk", 3), ("Kitchen", 3), ("Outdoor", 2)])

    def test_putting_a_product_back_on_sale_lists_it(self):
        response = self.put_product(self.manager(), 9, "Camping lantern", 3, 2200, True)
        self.assertEqual(response.status_code, 200)
        self.assertIs(response.json()["active"], True)
        self.assertEqual(self.get_as(None, "/api/products?q=lantern").json()["total"], 1)

    def test_the_category_counts_follow_a_product_taken_off_sale(self):
        self.assertEqual(self.put_product(self.manager(), 3, "Oak cutting board", 1, 2450, False).status_code, 200)
        kitchen = self.get_as(None, "/api/categories").json()[1]
        self.assertEqual(kitchen["name"], "Kitchen")
        self.assertEqual(kitchen["productCount"], 2)

    def test_a_product_off_sale_cannot_be_ordered(self):
        self.assertEqual(self.put_product(self.manager(), 6, "Fountain pen", 2, 1800, False).status_code, 200)
        self.assertEqual(self.order(self.customer(), 6, 1).status_code, 400)

    def test_a_new_product_answers_created_with_its_category(self):
        response = self.post_as(self.manager(), "/api/products",
                                {"sku": "DSK-RUL-04", "name": "Steel ruler", "categoryId": 2, "priceCents": 450})
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["categoryName"], "Desk")
        self.assertIs(response.json()["active"], True)

    def test_a_product_page_shows_its_category_and_stock(self):
        response = self.get_as(None, "/api/products/4")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["categoryName"], "Desk")
        self.assertEqual(response.json()["available"], 1)

    def test_a_product_no_longer_sold_still_has_a_page(self):
        response = self.get_as(None, "/api/products/9")
        self.assertEqual(response.status_code, 200)
        self.assertIs(response.json()["active"], False)
        self.assertEqual(response.json()["available"], 1)

    def test_an_unknown_product_page_is_not_found(self):
        response = self.get_as(None, "/api/products/99")
        self.assertEqual(response.status_code, 404)
        self.assertIn("error", response.json())

    def test_a_bad_sku_is_refused(self):
        response = self.post_as(self.manager(), "/api/products",
                                {"sku": "KIT-TEAPOT", "name": "Teapot", "categoryId": 1, "priceCents": 2800})
        self.assertEqual(response.status_code, 400)
        self.assertEqual(response.json()["error"], "sku: must look like KIT-MUG-01")

    def test_a_new_product_can_be_read_back(self):
        created = self.post_as(self.manager(), "/api/products",
                               {"sku": "OUT-MAT-04", "name": "Sleeping mat", "categoryId": 3, "priceCents": 3400})
        response = self.get_as(None, f"/api/products/{created.json()['id']}")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["name"], "Sleeping mat")
        self.assertEqual(response.json()["categoryName"], "Outdoor")
