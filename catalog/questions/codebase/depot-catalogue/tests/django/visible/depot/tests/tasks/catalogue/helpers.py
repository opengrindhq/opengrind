"""What the catalogue tests share: signing in, and sending a product as the catalogue endpoints take it."""
from depot.tests.base import DepotTestCase

SHIP_TO = {"name": "June Park", "line1": "12 Alder Street", "city": "Millbrook", "postalCode": "MB1 2AA"}


class CatalogueTestCase(DepotTestCase):

    def manager(self):
        return self.login("owen.price@depot.test", "manager-pass-1")

    def customer(self):
        return self.login("june.park@mail.test", "customer-pass-1")

    def put_product(self, token, product_id, name, category_id, price_cents, active):
        body = {"name": name, "categoryId": category_id, "priceCents": price_cents, "active": active}
        return self.client.put(f"/api/products/{product_id}", body, content_type="application/json",
                               headers={"Authorization": "Bearer " + token})

    def order(self, token, product_id, quantity):
        """A customer orders one line of a product."""
        body = {"lines": [{"productId": product_id, "quantity": quantity}], "shipTo": SHIP_TO}
        return self.post_as(token, "/api/orders", body)

    def post_as(self, token, path, body):
        return self.client.post(path, body, content_type="application/json",
                                headers={"Authorization": "Bearer " + token})

    def get_as(self, token, path):
        if token is None:
            return self.client.get(path)
        return self.client.get(path, headers={"Authorization": "Bearer " + token})
