from limiter import Limiter


class RateLimiter:
    """The class the tests call. It only passes calls along to the Limiter."""

    def __init__(self, limit, window):
        self.limiter = Limiter(limit, window)

    def allow(self, key, at):
        return self.limiter.allow(key, at)

    def remaining(self, key, at):
        return self.limiter.remaining(key, at)

    def define_tier(self, tier, limit):
        self.limiter.define_tier(tier, limit)

    def assign_tier(self, key, tier):
        return self.limiter.assign_tier(key, tier)

    def retry_after(self, key, at):
        return self.limiter.retry_after(key, at)

    def set_algorithm(self, name):
        return self.limiter.set_algorithm(name)
