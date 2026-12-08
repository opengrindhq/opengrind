from collections import deque

from rules import RULES
from tiers import Tiers


class Limiter:
    def __init__(self, limit, window):
        self.window = window
        self.tiers = Tiers(limit)
        self.rules = RULES
        self.rule = self.rules["fixed"]
        self.history = {}  # key -> times of allowed requests, oldest first

    def allow(self, key, at):
        limit = self.tiers.limit_for(key)
        times = self._times_of(key, at)
        if limit <= 0 or self.rule.used(times, at, self.window) >= limit:
            return False
        times.append(at)
        return True

    def remaining(self, key, at):
        limit = self.tiers.limit_for(key)
        if limit <= 0:
            return 0
        used = self.rule.used(self._times_of(key, at), at, self.window)
        return max(0, limit - used)

    def retry_after(self, key, at):
        limit = self.tiers.limit_for(key)
        if limit <= 0:
            return -1
        rule = self.rule  # read once, so both questions go to the same rule
        times = self._times_of(key, at)
        if rule.used(times, at, self.window) < limit:
            return 0
        return rule.wait(times, at, self.window, limit)

    def define_tier(self, tier, limit):
        self.tiers.define(tier, limit)

    def assign_tier(self, key, tier):
        return self.tiers.assign(key, tier)

    def set_algorithm(self, name):
        rule = self.rules.get(name)
        if rule is None:
            return False
        self.rule = rule
        return True

    def _times_of(self, key, at):
        """The caller's history without the times too old to count again. Calls arrive in time order."""
        times = self.history.setdefault(key, deque())
        while times and times[0] <= at - self.window:
            times.popleft()
        return times
