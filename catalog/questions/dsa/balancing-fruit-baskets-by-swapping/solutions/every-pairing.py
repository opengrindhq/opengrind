from collections import Counter
from itertools import permutations


def min_cost(basket1: list[int], basket2: list[int]) -> int:
    count1, count2 = Counter(basket1), Counter(basket2)
    from_first, from_second = [], []
    for cost in count1.keys() | count2.keys():
        in_first, in_second = count1[cost], count2[cost]
        if (in_first + in_second) % 2:
            return -1
        half = (in_first + in_second) // 2
        from_first += [cost] * (in_first - half)  # a negative count adds nothing
        from_second += [cost] * (in_second - half)
    cheapest = min(min(basket1), min(basket2))
    detour = 2 * cheapest
    best = float("inf")
    for order in permutations(from_second):
        prices = [min(a, b, detour) for a, b in zip(from_first, order)]
        total = sum(prices)
        best = min(best, total)
    return best
