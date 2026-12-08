"""What every HTTP-level test runs with: the clock stands at Monday 15 March 2027, 09:00 UTC and the release job is
off. Each test runs in a transaction that is rolled back, so each one starts from the demo data in the README."""
from django.conf import settings
from django.test import TestCase, override_settings

TEST_DEPOT = {**settings.DEPOT, "CLOCK_FIXED_INSTANT": "2027-03-15T09:00:00Z", "RELEASE_ENABLED": False}


@override_settings(DEPOT=TEST_DEPOT)
class DepotTestCase(TestCase):

    def login(self, email: str, password: str) -> str:
        """Signs in and returns the bearer token."""
        response = self.client.post("/api/auth/login", {"email": email, "password": password},
                                    content_type="application/json")
        self.assertEqual(response.status_code, 200)
        return response.json()["token"]
