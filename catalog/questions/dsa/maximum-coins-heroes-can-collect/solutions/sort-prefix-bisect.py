from bisect import bisect_right
from itertools import accumulate


def max_coins(heroes: list[int], monsters: list[int], coins: list[int]) -> list[int]:
    order = sorted(range(len(monsters)), key=lambda i: monsters[i])
    powers = [monsters[i] for i in order]
    totals = [0] + list(accumulate(coins[i] for i in order))
    return [totals[bisect_right(powers, h)] for h in heroes]
