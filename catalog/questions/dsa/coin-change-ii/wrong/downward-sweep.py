from typing import List


def change(amount: int, coins: List[int]) -> int:
    # The zero-one knapsack loop from memory: amounts swept from high to low.
    ways = [0] * (amount + 1)
    ways[0] = 1
    for coin in coins:
        for a in range(amount, coin - 1, -1):
            ways[a] += ways[a - coin]
    return ways[amount]
