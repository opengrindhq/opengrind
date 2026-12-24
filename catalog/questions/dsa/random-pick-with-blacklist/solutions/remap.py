import random


class Solution:
    def __init__(self, n, blacklist, blacklist_size):
        self.size = n - blacklist_size
        self.standins = {}
        blocked = set(blacklist)
        # The next value past the draws that may be free.
        candidate = self.size
        for b in blacklist:
            if b < self.size:
                while candidate in blocked:
                    candidate += 1
                free = candidate
                self.standins[b] = free
                candidate = free + 1

    def pick(self):
        r = random.randrange(self.size)
        return self.standins.get(r, r)
