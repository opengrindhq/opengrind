import sys

MOD = 1_000_000_007
# fib(1000) recurses about 1000 levels deep, two frames per level.
sys.setrecursionlimit(10000)


def memoize(fn, on_compute):
    cache = {}

    def wrapper(*args):
        key = args  # the whole argument list, so f(1, 2) and f(2, 1) differ
        if key in cache:  # a membership test, not a truth test: a stored 0 is a hit
            return cache[key]
        on_compute()
        result = fn(*args)
        cache[key] = result
        return result

    return wrapper


class Memoizer:
    def __init__(self):
        self.count = 0
        self.fib = memoize(self._fib, self._counted)

    def _counted(self):
        self.count += 1

    def _fib(self, n):
        if n < 2:
            return n
        # The recursive steps go through the cached wrapper, not straight back here.
        return (self.fib(n - 1) + self.fib(n - 2)) % MOD

    def call(self, n):
        return self.fib(n)

    def compute_count(self):
        return self.count
