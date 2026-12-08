"""What the picking tests share: signing in, placing and paying for an order, picking and shipping, reading shelves."""
from depot.tests.base import DepotTestCase

SHIP_TO = {"name": "A Customer", "line1": "1 Test Row", "city": "Millbrook", "postalCode": "MB1 1AA"}


class PickingTestCase(DepotTestCase):

    def picker(self):
        return self.login("lena.brandt@depot.test", "picker-pass-1")

    def manager(self):
        return self.login("owen.price@depot.test", "manager-pass-1")

    def customer(self, email):
        return self.login(email, "customer-pass-1")

    def place_and_pay(self, token, *lines):
        """A customer places an order with these lines, each (product id, quantity), and pays for it; returns its id."""
        body = {"lines": [{"productId": p, "quantity": q} for p, q in lines], "shipTo": SHIP_TO}
        placed = self.post_as(token, "/api/orders", body)
        self.assertEqual(placed.status_code, 201)
        order_id = placed.json()["id"]
        self.assertEqual(self.pay(token, order_id).status_code, 200)
        return order_id

    def pay(self, token, order_id):
        return self.post_as(token, f"/api/orders/{order_id}/pay", {"paymentReference": "PAY-0001"})

    def pick(self, token, order_id):
        return self.post_as(token, f"/api/orders/{order_id}/pick")

    def ship(self, token, order_id, carrier, tracking_code):
        return self.post_as(token, f"/api/orders/{order_id}/ship", {"carrier": carrier, "trackingCode": tracking_code})

    def queue(self, token):
        return self.get_as(token, "/api/picking/queue")

    def shelves(self, product_id):
        """A product's shelves, in location-code order, as the manager reads them."""
        response = self.get_as(self.manager(), f"/api/stock?productId={product_id}")
        self.assertEqual(response.status_code, 200)
        return response.json()

    def status_of(self, order_id):
        """The status of an order, as the manager reads it."""
        response = self.get_as(self.manager(), f"/api/orders/{order_id}")
        self.assertEqual(response.status_code, 200)
        return response.json()["status"]

    def post_as(self, token, path, body=None):
        headers = {"Authorization": "Bearer " + token}
        if body is None:
            return self.client.post(path, content_type="application/json", headers=headers)
        return self.client.post(path, body, content_type="application/json", headers=headers)

    def get_as(self, token, path):
        return self.client.get(path, headers={"Authorization": "Bearer " + token})
