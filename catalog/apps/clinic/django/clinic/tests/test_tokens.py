import base64
from datetime import datetime, timedelta

from django.test import SimpleTestCase

from clinic.config.clock import FixedClock
from clinic.security.tokens import Principal, TokenService

NOW = datetime(2027, 3, 15, 13, 0)


def at(now):
    return TokenService("a-test-secret-of-some-length", timedelta(hours=8), FixedClock(now))


class TokenServiceTest(SimpleTestCase):

    def test_a_token_it_issued_is_valid(self):
        tokens = at(NOW)
        token = tokens.issue(42, "DOCTOR").token
        self.assertEqual(tokens.verify(token), Principal(42, "DOCTOR"))

    def test_an_edited_token_is_rejected(self):
        tokens = at(NOW)
        token = tokens.issue(42, "PATIENT").token
        forged = base64.urlsafe_b64encode(b"42:ADMIN:9999999999").decode().rstrip("=") + token[token.index("."):]
        self.assertIsNone(tokens.verify(forged))

    def test_a_token_expires_after_its_lifetime(self):
        token = at(NOW).issue(7, "PATIENT").token
        self.assertIsNotNone(at(NOW + timedelta(hours=8) - timedelta(seconds=1)).verify(token))
        self.assertIsNone(at(NOW + timedelta(hours=8)).verify(token))

    def test_garbage_is_rejected(self):
        tokens = at(NOW)
        self.assertIsNone(tokens.verify(""))
        self.assertIsNone(tokens.verify("no-dot-here"))
        self.assertIsNone(tokens.verify("abc."))
