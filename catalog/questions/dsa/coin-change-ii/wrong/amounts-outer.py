from typing import List


def change(amount: int, coins: List[int]) -> int:
    # The fewest-coins table with "min" replaced by a sum: amounts outside, coins inside.
    ways = [0] * (amount + 1)
    ways[0] = 1
    for a in range(1, amount + 1):
        for coin in coins:
            if coin <= a:
                ways[a] += ways[a - coin]
    return ways[amount]
