from typing import List


def coin_change(coins: List[int], amount: int) -> int:
    # amount + 1 coins is more than any real answer needs (amount coins of value 1),
    # so it marks "can't be paid" and never wins a minimum.
    unreachable = amount + 1
    best = [0] + [unreachable] * amount
    for total in range(1, amount + 1):
        fewest = unreachable
        for coin in coins:
            if coin <= total:
                left = total - coin
                fewest = min(fewest, best[left] + 1)
        best[total] = fewest
    return -1 if best[amount] == unreachable else best[amount]
