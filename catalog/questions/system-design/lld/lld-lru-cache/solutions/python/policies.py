class Policy:
    """Picks the key to drop. It reads the two orders and never changes them."""

    def victim(self, by_use, by_age):
        raise NotImplementedError


class LeastRecentlyUsed(Policy):
    def victim(self, by_use, by_age):
        return next(iter(by_use))


class FirstInFirstOut(Policy):
    def victim(self, by_use, by_age):
        return next(iter(by_age))


POLICIES = {"lru": LeastRecentlyUsed(), "fifo": FirstInFirstOut()}
