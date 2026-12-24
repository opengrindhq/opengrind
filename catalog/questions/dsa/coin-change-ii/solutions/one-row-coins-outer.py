from typing import List


def change(amount: int, coins: List[int]) -> int:
    # ways[a]: combinations of the coins handled so far that pay exactly a.
    ways = [0] * (amount + 1)
    ways[0] = 1  # the empty combination
    for coin in coins:
        # Upward, so ways[rest] already counts combinations that use this coin,
        # which is what lets it be used more than once.
        for a in range(coin, amount + 1):
            rest = a - coin
            skip = ways[a]  # combinations without this coin
            use = ways[rest]  # combinations that use it at least once
            ways[a] = skip + use
    return ways[amount]
