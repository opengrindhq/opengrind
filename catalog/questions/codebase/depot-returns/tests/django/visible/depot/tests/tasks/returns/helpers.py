"""What the returns tests share: signing in as each kind of user and asking for a return."""
from depot.tests.base import DepotTestCase


class ReturnsTestCase(DepotTestCase):

    def manager(self):
        return self.login("owen.price@depot.test", "manager-pass-1")

    def picker(self):
        return self.login("lena.brandt@depot.test", "picker-pass-1")

    def customer(self, email):
        return self.login(email, "customer-pass-1")

    def request_return(self, token, order_id, *lines):
        """A customer asks to return these lines, each (order line id, quantity), of an order."""
        body = {"orderId": order_id, "reason": "Not what I wanted",
                "lines": [{"lineId": line, "quantity": quantity} for line, quantity in lines]}
        return self.post_as(token, "/api/returns", body)

    def id_of(self, response):
        self.assertEqual(response.status_code, 201)
        return response.json()["id"]

    def post_as(self, token, path, body=None):
        headers = {"Authorization": "Bearer " + token}
        if body is None:
            return self.client.post(path, content_type="application/json", headers=headers)
        return self.client.post(path, body, content_type="application/json", headers=headers)

    def get_as(self, token, path):
        return self.client.get(path, headers={"Authorization": "Bearer " + token})
