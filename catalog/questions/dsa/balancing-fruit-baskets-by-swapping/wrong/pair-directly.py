from collections import Counter


def min_cost(basket1: list[int], basket2: list[int]) -> int:
    # Wrong on purpose: pairs the misplaced fruits in order and pays only the direct swap for each pair.
    count1, count2 = Counter(basket1), Counter(basket2)
    from_first, from_second = [], []
    for cost in count1.keys() | count2.keys():
        diff = count1[cost] - count2[cost]
        if diff % 2:
            return -1
        if diff > 0:
            from_first += [cost] * (diff // 2)
        else:
            from_second += [cost] * (-diff // 2)
    from_first.sort()
    from_second.sort()
    return sum(min(a, b) for a, b in zip(from_first, from_second))
