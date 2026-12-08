"""What the checkout tests share: placing an order and reading a product's shelves."""
from depot.tests.base import DepotTestCase

SHIP_TO = {"name": "A Customer", "line1": "1 Test Row", "city": "Millbrook", "postalCode": "MB1 1AA"}


class CheckoutTestCase(DepotTestCase):

    def customer(self, email):
        return self.login(email, "customer-pass-1")

    def checkout(self, token, *lines):
        """Places an order with these lines, each (product id, quantity), to a test address."""
        body = {"lines": [{"productId": p, "quantity": q} for p, q in lines], "shipTo": SHIP_TO}
        return self.client.post("/api/orders", body, content_type="application/json", headers=self.auth(token))

    def stock(self, product_id):
        """The product's shelves, in location-code order, as the manager sees them."""
        response = self.client.get(f"/api/stock?productId={product_id}",
                                   headers=self.auth(self.login("owen.price@depot.test", "manager-pass-1")))
        self.assertEqual(response.status_code, 200)
        return response.json()

    def post_as(self, token, path, body=None):
        if body is None:
            return self.client.post(path, headers=self.auth(token))
        return self.client.post(path, body, content_type="application/json", headers=self.auth(token))

    @staticmethod
    def auth(token):
        return {"Authorization": "Bearer " + token}
