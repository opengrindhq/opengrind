"""What every HTTP-level test runs with: the clinic's clock stands at Monday 15 March 2027, 09:00 clinic time
(13:00 UTC) and the reminder job is off. Each test runs in a transaction that is rolled back, so each one starts
from the demo data in the README."""
from django.conf import settings
from django.test import TestCase, override_settings

TEST_CLINIC = {**settings.CLINIC, "CLOCK_FIXED_INSTANT": "2027-03-15T13:00:00Z", "REMINDERS_ENABLED": False}


@override_settings(CLINIC=TEST_CLINIC)
class ClinicTestCase(TestCase):
    pass
