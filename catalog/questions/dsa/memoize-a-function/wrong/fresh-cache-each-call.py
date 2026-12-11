import sys

MOD = 1_000_000_007
sys.setrecursionlimit(10000)


class Memoizer:
    def __init__(self):
        self.count = 0

    def call(self, n):
        cache = {}  # made anew on every call, so nothing carries over

        def fib(k):
            if k in cache:
                return cache[k]
            self.count += 1
            cache[k] = k if k < 2 else (fib(k - 1) + fib(k - 2)) % MOD
            return cache[k]

        return fib(n)

    def compute_count(self):
        return self.count
