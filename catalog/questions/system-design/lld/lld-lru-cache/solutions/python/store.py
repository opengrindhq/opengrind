from collections import OrderedDict

from policies import POLICIES


class Cache:
    def __init__(self, capacity):
        self.capacity = capacity
        self.values = {}
        self.by_use = OrderedDict()  # least recently used first
        self.by_age = OrderedDict()  # added earliest first
        self.policies = POLICIES  # shared by every cache, which is safe: a policy holds nothing
        self.policy = self.policies["lru"]
        self.hit_count = 0
        self.miss_count = 0
        self.eviction_count = 0

    def put(self, key, value):
        if self.capacity <= 0:
            return
        if key in self.values:
            self.values[key] = value
            self._touch(key)
            return
        if len(self.values) >= self.capacity:
            self._drop(self.policy.victim(self.by_use, self.by_age))
            self.eviction_count += 1
        self.values[key] = value
        self.by_use[key] = None
        self.by_age[key] = None

    def get(self, key):
        if key not in self.values:
            self.miss_count += 1
            return -1
        self.hit_count += 1
        self._touch(key)
        return self.values[key]

    def has(self, key):
        return key in self.values

    def size(self):
        return len(self.values)

    def recent_keys(self):
        return list(reversed(self.by_use))

    def set_policy(self, name):
        policy = self.policies.get(name)
        if policy is None:
            return False
        self.policy = policy
        return True

    def _touch(self, key):
        self.by_use.move_to_end(key)

    def _drop(self, key):
        del self.values[key]
        del self.by_use[key]
        del self.by_age[key]
