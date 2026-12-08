from typing import List


def coin_change(coins: List[int], amount: int) -> int:
    best = [0] + [-1] * amount  # -1 means "can't be paid"
    for total in range(1, amount + 1):
        smallest = None
        for coin in coins:
            if coin <= total:
                candidate = best[total - coin] + 1
                if smallest is None or candidate < smallest:
                    smallest = candidate
        best[total] = smallest if smallest is not None else -1
    return best[amount]
