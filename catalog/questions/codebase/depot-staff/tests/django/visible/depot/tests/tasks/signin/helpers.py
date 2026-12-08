"""What the sign-in tests share: signing up and in, staff accounts, and a token made with the app's own secret."""
import base64
import hashlib
import hmac
from datetime import datetime

from django.conf import settings

from depot.tests.base import DepotTestCase


def _encode(data: bytes) -> str:
    return base64.urlsafe_b64encode(data).decode("ascii").rstrip("=")


class SigninTestCase(DepotTestCase):

    def account(self, email, password, full_name, role=None):
        """A body for POST /api/auth/register, or with a role for POST /api/admin/users."""
        body = {"email": email, "password": password, "fullName": full_name}
        return body if role is None else {**body, "role": role}

    def token_for(self, user_id, role, expires_at):
        """A token signed with the app's own secret, in the format depot.security.tokens describes."""
        epoch = int(datetime.fromisoformat(expires_at.replace("Z", "+00:00")).timestamp())
        encoded = _encode(f"{user_id}:{role}:{epoch}".encode("utf-8"))
        secret = settings.DEPOT["TOKEN_SECRET"].encode("utf-8")
        return f"{encoded}.{_encode(hmac.new(secret, encoded.encode('utf-8'), hashlib.sha256).digest())}"

    def login_as(self, email, password):
        return self.client.post("/api/auth/login", {"email": email, "password": password},
                                content_type="application/json")

    def register(self, body):
        return self.client.post("/api/auth/register", body, content_type="application/json")

    def admin(self):
        return self.login("admin@depot.test", "admin-pass-1")

    def post_as(self, token, path, body=None):
        headers = {"Authorization": "Bearer " + token}
        if body is None:
            return self.client.post(path, content_type="application/json", headers=headers)
        return self.client.post(path, body, content_type="application/json", headers=headers)

    def get_as(self, token, path):
        if token is None:
            return self.client.get(path)
        return self.client.get(path, headers={"Authorization": "Bearer " + token})
