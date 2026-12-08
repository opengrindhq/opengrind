from bitstore import BitStore
from hashing import STRATEGIES
from models import Pending
from sizing import Sizing


class Filter:
    """Plans an add, applies it to the bit store, and answers checks."""

    def __init__(self, bits, hashes):
        self.bits = max(1, min(1000000, bits))
        self.hashes = max(1, min(32, hashes))
        self.store = BitStore(self.bits)
        self.pending = {}
        self.strategy = STRATEGIES["polynomial"]

    def plan(self, item):
        if not item:
            return None
        masks = {}
        for p in self.strategy.positions(item, self.bits, self.hashes):
            masks[p // 8] = masks.get(p // 8, 0) | (1 << (p % 8))
        masks = dict(sorted(masks.items()))
        seen = {word: self.store.get(word) for word in masks}
        return Pending(masks, seen)

    def apply_plan(self, plan):
        newly = 0
        for word, mask in plan.masks.items():
            newly += self.store.set_bits(word, mask, plan.seen[word])
        return newly

    def add(self, item):
        plan = self.plan(item)
        return 0 if plan is None else self.apply_plan(plan)

    def begin(self, thread, item):
        if thread in self.pending:
            return False
        plan = self.plan(item)
        if plan is None:
            return False
        self.pending[thread] = plan
        return True

    def finish(self, thread):
        plan = self.pending.pop(thread, None)
        return -1 if plan is None else self.apply_plan(plan)

    def might_contain(self, item):
        if not item:
            return False
        return all(self.store.has(p) for p in self.strategy.positions(item, self.bits, self.hashes))

    def bits_set(self):
        return self.store.count_set()

    def retries(self):
        return self.store.retries()

    def false_alarm_ppm(self):
        return Sizing.false_alarm_ppm(self.store.count_set(), self.bits, self.hashes)

    def set_hashing(self, name):
        if self.pending or self.store.count_set() > 0 or name not in STRATEGIES:
            return False
        self.strategy = STRATEGIES[name]
        return True
