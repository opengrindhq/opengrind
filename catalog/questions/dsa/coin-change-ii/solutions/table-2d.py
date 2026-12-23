from typing import List


def change(amount: int, coins: List[int]) -> int:
    n = len(coins)
    # ways[i][a]: combinations of coins[i:] that pay exactly a. Row n has no coins left.
    ways = [[0] * (amount + 1) for _ in range(n + 1)]
    for i in range(n + 1):
        ways[i][0] = 1  # paying nothing: the empty combination
    for i in range(n - 1, -1, -1):
        coin = coins[i]
        for a in range(1, amount + 1):
            skip = ways[i + 1][a]  # never use coins[i]
            use = 0
            rest = a - coin
            if rest >= 0:
                use = ways[i][rest]  # use it at least once; same row, so again is allowed
            ways[i][a] = skip + use
    return ways[0][amount]
