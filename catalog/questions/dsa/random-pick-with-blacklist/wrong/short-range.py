import random


class Solution:
    def __init__(self, n, blacklist, blacklist_size):
        self.size = n - blacklist_size
        blocked = set(blacklist)
        # Free values at or above the new range, in increasing order.
        free_tail = iter(x for x in range(self.size, n) if x not in blocked)
        # Each blacklisted value inside the range is replaced by a free value outside it.
        self.remap = {}
        for b in blacklist:
            if b < self.size:
                self.remap[b] = next(free_tail)

    def pick(self):
        r = random.randrange(self.size - 1) if self.size > 1 else 0
        return self.remap.get(r, r)
