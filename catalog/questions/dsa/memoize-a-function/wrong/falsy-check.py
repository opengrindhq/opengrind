import sys

MOD = 1_000_000_007
sys.setrecursionlimit(10000)


class Memoizer:
    def __init__(self):
        self.cache = {}
        self.count = 0

    def fib(self, n):
        if self.cache.get(n):  # a stored 0 reads as missing
            return self.cache[n]
        self.count += 1
        result = n if n < 2 else (self.fib(n - 1) + self.fib(n - 2)) % MOD
        self.cache[n] = result
        return result

    def call(self, n):
        return self.fib(n)

    def compute_count(self):
        return self.count
