import sys
from typing import List


def coin_change(coins: List[int], amount: int) -> int:
    # A coin of 1 makes the recursion amount calls deep; raise the limit if needed, never lower it.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), amount + 100))

    def fewest(rest):
        # Fewest coins that pay exactly `rest`, or None if it can't be paid.
        if rest == 0:
            return 0
        best = None
        for coin in coins:
            if coin <= rest:
                left = rest - coin
                after = fewest(left)  # coins still needed after this one
                if after is not None:
                    count = after + 1
                    if best is None or count < best:
                        best = count
        return best

    result = fewest(amount)
    return -1 if result is None else result
