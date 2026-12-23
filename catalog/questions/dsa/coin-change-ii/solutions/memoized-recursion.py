import sys
from typing import List


def change(amount: int, coins: List[int]) -> int:
    n = len(coins)
    # With a coin of 1 the recursion is about amount calls deep, past Python's default
    # limit of 1,000. Raise it if needed, never lower it.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), amount + n + 100))
    # memo[i][rest]: ways to pay rest with coins[i:]. None means not worked out yet.
    # It belongs to this call: a shared one would mix up different coin lists.
    memo = [[None] * (amount + 1) for _ in range(n)]

    def count(i, rest):
        if rest == 0:
            return 1
        if i == n:
            return 0
        if memo[i][rest] is not None:
            return memo[i][rest]
        coin = coins[i]
        skip = count(i + 1, rest)
        use = 0
        left = rest - coin
        if left >= 0:
            use = count(i, left)
        ways = skip + use
        memo[i][rest] = ways
        return ways

    return count(0, amount)
