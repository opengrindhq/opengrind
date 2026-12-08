from collections import Counter


def min_cost(basket1: list[int], basket2: list[int]) -> int:
    count1, count2 = Counter(basket1), Counter(basket2)
    misplaced = []
    for cost in count1.keys() | count2.keys():
        diff = count1[cost] - count2[cost]
        if diff % 2:
            return -1
        misplaced += [cost] * (abs(diff) // 2)
    if not misplaced:
        return 0
    cheapest = min(min(basket1), min(basket2))
    misplaced.sort()
    # Every swap moves two misplaced fruits, one from each side, so the cheaper half is what gets paid for.
    return sum(min(cost, 2 * cheapest) for cost in misplaced[: len(misplaced) // 2])
