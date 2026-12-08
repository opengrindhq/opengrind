"""Issues and checks bearer tokens. A token is `<payload>.<signature>`: the payload is
`userId:role:expiresAtEpochSecond` in URL-safe Base64, the signature an HMAC-SHA256 of the encoded payload with the
server's secret."""
import base64
import binascii
import hashlib
import hmac
from dataclasses import dataclass
from datetime import datetime, timedelta, timezone

from depot.config import Clock, depot_settings, get_clock
from depot.models import Role


@dataclass(frozen=True)
class Principal:
    """Who a valid token belongs to."""

    user_id: int
    role: str


@dataclass(frozen=True)
class IssuedToken:
    token: str
    expires_at: datetime


def _encode(data: bytes) -> str:
    return base64.urlsafe_b64encode(data).decode("ascii").rstrip("=")


def _decode(text: str) -> bytes:
    return base64.urlsafe_b64decode(text + "=" * (-len(text) % 4))


class TokenService:
    def __init__(self, secret: str, ttl: timedelta, clock: Clock):
        if not secret or len(secret) < 16:
            raise ValueError("DEPOT['TOKEN_SECRET'] must be at least 16 characters")
        self.secret = secret.encode("utf-8")
        self.ttl = ttl
        self.clock = clock

    def issue(self, user_id: int, role: str) -> IssuedToken:
        expires_at = self.clock.now() + self.ttl
        epoch = int(expires_at.replace(tzinfo=timezone.utc).timestamp())
        encoded = _encode(f"{user_id}:{role}:{epoch}".encode("utf-8"))
        return IssuedToken(f"{encoded}.{self._sign(encoded)}", expires_at)

    def verify(self, token: str | None) -> Principal | None:
        """The token's owner, or None for a token that is malformed, forged or expired."""
        if not token:
            return None
        dot = token.find(".")
        if dot <= 0 or dot == len(token) - 1:
            return None
        encoded, signature = token[:dot], token[dot + 1:]
        if not hmac.compare_digest(self._sign(encoded).encode("utf-8"), signature.encode("utf-8")):
            return None
        try:
            parts = _decode(encoded).decode("utf-8").split(":")
            if len(parts) != 3 or parts[1] not in Role.values:
                return None
            expires_at = datetime.fromtimestamp(int(parts[2]), timezone.utc).replace(tzinfo=None)
            if self.clock.now() >= expires_at:
                return None
            return Principal(int(parts[0]), parts[1])
        except (ValueError, binascii.Error, UnicodeDecodeError, OverflowError, OSError):
            return None

    def _sign(self, encoded_payload: str) -> str:
        return _encode(hmac.new(self.secret, encoded_payload.encode("utf-8"), hashlib.sha256).digest())


def token_service() -> TokenService:
    settings = depot_settings()
    return TokenService(settings.token_secret, settings.token_ttl, get_clock())
