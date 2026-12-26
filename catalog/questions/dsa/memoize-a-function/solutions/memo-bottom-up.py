MOD = 1_000_000_007


class Memoizer:
    def __init__(self):
        self.cache = {}

    def call(self, n):
        if n in self.cache:
            return self.cache[n]
        if n < 2:
            self.cache[n] = n
            return n
        # The recursion would ask for every k from n down to 0, so fill the
        # missing ones from the bottom: same keys, same count, no deep stack.
        for k in range(n + 1):
            if k not in self.cache:
                value = k if k < 2 else (self.cache[k - 1] + self.cache[k - 2]) % MOD
                self.cache[k] = value
        return self.cache[n]

    def compute_count(self):
        return len(self.cache)
