import random


class Solution:
    def __init__(self, n, blacklist, blacklist_size):
        self.n = n
        self.blocked = set(blacklist)

    def pick(self):
        r = random.randrange(self.n)
        # Mistake: a blacklisted draw falls back to 0 instead of drawing again.
        return 0 if r in self.blocked else r
