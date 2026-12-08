class Tiers:
    def __init__(self, default_limit):
        self.default_limit = default_limit
        self.limits = {}
        self.tier_of = {}

    def define(self, tier, limit):
        self.limits[tier] = limit

    def assign(self, key, tier):
        if tier not in self.limits:
            return False
        self.tier_of[key] = tier
        return True

    def limit_for(self, key):
        tier = self.tier_of.get(key)
        return self.default_limit if tier is None else self.limits[tier]
