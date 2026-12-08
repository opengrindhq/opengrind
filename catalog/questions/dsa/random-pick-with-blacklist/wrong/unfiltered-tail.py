import random


class Solution:
    def __init__(self, n, blacklist, blacklist_size):
        self.size = n - blacklist_size
        # Mistake: the free tail is not filtered, so a blacklisted value above the range can be used.
        tail = iter(range(self.size, n))
        self.remap = {}
        for b in blacklist:
            if b < self.size:
                self.remap[b] = next(tail)

    def pick(self):
        r = random.randrange(self.size)
        return self.remap.get(r, r)
