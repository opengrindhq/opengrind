import random


class Solution:
    def __init__(self, n, blacklist, blacklist_size):
        self.n = n
        self.blocked = set(blacklist)

    def pick(self):
        # Draw until the value is not blacklisted.
        while True:
            value = random.randrange(self.n)
            if value not in self.blocked:
                return value
