from collections import Counter


def min_cost(basket1: list[int], basket2: list[int]) -> int:
    count1, count2 = Counter(basket1), Counter(basket2)
    misplaced = []
    for cost in count1.keys() | count2.keys():
        diff = count1[cost] - count2[cost]
        if diff % 2:
            return -1
        misplaced += [cost] * (abs(diff) // 2)
    cheapest = min(min(basket1), min(basket2))
    detour = 2 * cheapest
    misplaced.sort()
    # Every swap settles two misplaced fruits, so only the cheaper half is ever paid for.
    swaps = len(misplaced) // 2
    total = 0
    for i in range(swaps):
        price = min(misplaced[i], detour)
        total += price
    return total
