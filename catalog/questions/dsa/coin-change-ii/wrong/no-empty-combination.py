from typing import List


def change(amount: int, coins: List[int]) -> int:
    # "No coins can't pay anything", so the count for 0 stays 0; instead each coin
    # seeds one way for its own value.
    ways = [0] * (amount + 1)
    for coin in coins:
        if coin <= amount:
            ways[coin] += 1
            for a in range(coin + 1, amount + 1):
                ways[a] += ways[a - coin]
    return ways[amount]
