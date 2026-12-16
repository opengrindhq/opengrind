import sys
from typing import List


def coin_change(coins: List[int], amount: int) -> int:
    # With a coin of 1 the recursion is amount calls deep, past Python's default limit
    # of 1,000. Raise it if needed, never lower it.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), amount + 100))
    unreachable = float("inf")
    memo = {0: 0}

    def fewest(rest):
        if rest in memo:
            return memo[rest]
        best = unreachable
        for coin in coins:
            if coin <= rest:
                left = rest - coin
                after = fewest(left)  # coins still needed after this one
                count = after + 1
                best = min(best, count)
        # Cache unreachable remainders too, or they are explored again and again.
        memo[rest] = best
        return best

    result = fewest(amount)
    return -1 if result == unreachable else result
