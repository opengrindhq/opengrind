from bisect import bisect_left
from itertools import accumulate


def max_coins(heroes: list[int], monsters: list[int], coins: list[int]) -> list[int]:
    # Wrong on purpose: bisect_left stops before monsters whose power equals the hero's.
    order = sorted(range(len(monsters)), key=lambda i: monsters[i])
    powers = [monsters[i] for i in order]
    totals = [0] + list(accumulate(coins[i] for i in order))
    return [totals[bisect_left(powers, h)] for h in heroes]
