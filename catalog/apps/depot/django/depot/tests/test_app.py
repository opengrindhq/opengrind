from django.db import connection
from django.test.utils import CaptureQueriesContext

from depot.tests.base import DepotTestCase


class DepotApplicationTests(DepotTestCase):

    def test_products_are_listed_without_signing_in(self):
        response = self.client.get("/api/products")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["total"], 8)
        self.assertEqual(response.json()["items"][0]["name"], "Desk lamp")
        self.assertEqual(response.json()["items"][0]["available"], 1)

    def test_signed_in_user_sees_their_profile(self):
        token = self.login("june.park@mail.test", "customer-pass-1")
        response = self.client.get("/api/me", headers={"Authorization": "Bearer " + token})
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["role"], "CUSTOMER")
        self.assertEqual(response.json()["userId"], 5)

    def test_wrong_password_is_rejected(self):
        response = self.client.post("/api/auth/login",
                                    {"email": "june.park@mail.test", "password": "not-her-password"},
                                    content_type="application/json")
        self.assertEqual(response.status_code, 401)
        self.assertEqual(response.json()["error"], "invalid email or password")

    def test_protected_endpoints_need_a_token(self):
        response = self.client.get("/api/orders/mine")
        self.assertEqual(response.status_code, 401)
        self.assertEqual(response.json()["error"], "authentication required")

    def test_the_query_counter_sees_each_query(self):
        token = self.login("owen.price@depot.test", "manager-pass-1")
        with CaptureQueriesContext(connection) as queries:
            response = self.client.get("/api/orders?size=12", headers={"Authorization": "Bearer " + token})
        self.assertEqual(response.status_code, 200)
        self.assertEqual(len(response.json()["items"]), 12)
        self.assertGreaterEqual(len(queries), 1)
        self.assertLessEqual(len(queries), 4)
