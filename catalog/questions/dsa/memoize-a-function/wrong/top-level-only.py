MOD = 1_000_000_007


class Memoizer:
    def __init__(self):
        self.cache = {}
        self.count = 0

    def fib(self, n):
        self.count += 1
        if n < 2:
            return n
        # Calls itself directly, so the inner steps never see the cache.
        newer = self.fib(n - 1)
        older = self.fib(n - 2)
        total = (newer + older) % MOD
        return total

    def call(self, n):
        if n not in self.cache:
            self.cache[n] = self.fib(n)
        return self.cache[n]

    def compute_count(self):
        return self.count
