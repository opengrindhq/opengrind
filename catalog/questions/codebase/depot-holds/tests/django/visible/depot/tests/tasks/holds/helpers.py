"""What the holds tests share: signing in, placing and paying for an order, reading the day's sales and a shelf."""
from depot.tests.base import DepotTestCase

SHIP_TO = {"name": "A Customer", "line1": "1 Test Row", "city": "Millbrook", "postalCode": "MB1 1AA"}


class HoldsTestCase(DepotTestCase):

    def admin(self):
        return self.login("admin@depot.test", "admin-pass-1")

    def manager(self):
        return self.login("owen.price@depot.test", "manager-pass-1")

    def customer(self, email):
        return self.login(email, "customer-pass-1")

    def place_order(self, token, *lines):
        """Places an order with these lines, each (product id, quantity), and returns its id."""
        body = {"lines": [{"productId": p, "quantity": q} for p, q in lines], "shipTo": SHIP_TO}
        response = self.post_as(token, "/api/orders", body)
        self.assertEqual(response.status_code, 201)
        return response.json()["id"]

    def pay(self, token, order_id):
        return self.post_as(token, f"/api/orders/{order_id}/pay", {"paymentReference": "PAY-0001"})

    def cancel(self, token, order_id):
        return self.post_as(token, f"/api/orders/{order_id}/cancel")

    def release_now(self):
        return self.post_as(self.admin(), "/api/admin/reservations/release")

    def status_of(self, order_id):
        """The status of an order, as the manager reads it."""
        response = self.get_as(self.manager(), f"/api/orders/{order_id}")
        self.assertEqual(response.status_code, 200)
        return response.json()["status"]

    def todays_sales(self):
        """The sales report for Monday 15 March 2027."""
        response = self.get_as(self.manager(), "/api/reports/sales?from=2027-03-15&to=2027-03-15")
        self.assertEqual(response.status_code, 200)
        return response.json()

    def shelves(self, product_id):
        """A product's shelves, in location-code order."""
        response = self.get_as(self.manager(), f"/api/stock?productId={product_id}")
        self.assertEqual(response.status_code, 200)
        return response.json()

    def post_as(self, token, path, body=None):
        headers = {"Authorization": "Bearer " + token}
        if body is None:
            return self.client.post(path, content_type="application/json", headers=headers)
        return self.client.post(path, body, content_type="application/json", headers=headers)

    def get_as(self, token, path):
        return self.client.get(path, headers={"Authorization": "Bearer " + token})
