from dataclasses import dataclass

NEVER = -1  # an expiry minute that never comes
PUT = "put"
REMOVE = "remove"


@dataclass
class Entry:
    """One value and the minute it expires."""

    value: str
    expires_at: int = NEVER

    def is_live(self, now):
        return self.expires_at == NEVER or now < self.expires_at


@dataclass(frozen=True)
class Change:
    """One record of the disk: a put or a removal."""

    op: str
    key: str
    value: str
    expires_at: int

    @staticmethod
    def put(key, value, expires_at):
        return Change(PUT, key, value, expires_at)

    @staticmethod
    def remove(key):
        return Change(REMOVE, key, "", NEVER)
