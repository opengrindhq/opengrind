"""What the search tests share: reading a page of the product list and counting the queries a request takes."""
from django.db import connection
from django.test.utils import CaptureQueriesContext

from depot.tests.base import DepotTestCase


class SearchTestCase(DepotTestCase):

    def read(self, path):
        """The page the product list answers with. Anyone may read it, so no token is sent."""
        response = self.client.get(path)
        self.assertEqual(response.status_code, 200)
        return response.json()

    def names(self, page):
        return [item["name"] for item in page["items"]]

    def queries_for(self, path):
        """How many queries the request takes."""
        with CaptureQueriesContext(connection) as queries:
            self.read(path)
        return len(queries)
