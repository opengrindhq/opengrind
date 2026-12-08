"""What the orders-list tests share: reading a list and counting the queries a request takes."""
from django.db import connection
from django.test.utils import CaptureQueriesContext

from depot.tests.base import DepotTestCase


class OrderListTestCase(DepotTestCase):

    def manager(self):
        return self.login("owen.price@depot.test", "manager-pass-1")

    def get_as(self, token, path):
        return self.client.get(path, headers={"Authorization": "Bearer " + token})

    def read(self, token, path):
        response = self.get_as(token, path)
        self.assertEqual(response.status_code, 200)
        return response.json()

    def queries_for(self, token, path):
        """How many queries the request takes."""
        with CaptureQueriesContext(connection) as queries:
            response = self.get_as(token, path)
        self.assertEqual(response.status_code, 200)
        return len(queries)
