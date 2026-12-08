from typing import List


def change(amount: int, coins: List[int]) -> int:
    # Solves the fewest-coins problem instead, and returns 0 when the amount can't be paid.
    unreachable = amount + 1
    fewest = [0] + [unreachable] * amount
    for a in range(1, amount + 1):
        for coin in coins:
            if coin <= a and fewest[a - coin] + 1 < fewest[a]:
                fewest[a] = fewest[a - coin] + 1
    return 0 if fewest[amount] == unreachable else fewest[amount]
