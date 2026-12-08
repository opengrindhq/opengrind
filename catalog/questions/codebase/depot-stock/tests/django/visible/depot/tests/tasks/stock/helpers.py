"""What the stock tests share: signing in and sending a count correction."""
from depot.tests.base import DepotTestCase


class StockTestCase(DepotTestCase):

    def manager(self):
        return self.login("owen.price@depot.test", "manager-pass-1")

    def picker(self):
        return self.login("lena.brandt@depot.test", "picker-pass-1")

    def correct(self, token, product_id, location_id, delta):
        """Sends a count correction: `delta` units of a product on a location, by their ids."""
        body = {"productId": product_id, "locationId": location_id, "delta": delta, "reason": "stock count"}
        return self.client.post("/api/stock/adjustments", body, content_type="application/json",
                                headers={"Authorization": "Bearer " + token})

    def get_as(self, token, path):
        return self.client.get(path, headers={"Authorization": "Bearer " + token})

    def whole_list(self):
        """Every shelf's stock, as the manager reads it."""
        response = self.get_as(self.manager(), "/api/stock")
        self.assertEqual(response.status_code, 200)
        return response.json()
