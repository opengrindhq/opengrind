from functools import lru_cache
from typing import List


def change(amount: int, coins: List[int]) -> int:
    n = len(coins)

    # The cache belongs to this call: a module-level cache would mix up different coin lists.
    @lru_cache(maxsize=None)
    def count(i, rest):
        if rest == 0:
            return 1
        if i == n:
            return 0
        ways = count(i + 1, rest)
        if coins[i] <= rest:
            ways += count(i, rest - coins[i])
        return ways

    return count(0, amount)
