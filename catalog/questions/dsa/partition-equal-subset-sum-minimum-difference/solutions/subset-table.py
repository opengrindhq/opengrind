def min_subset_difference(arr: list[int]) -> int:
    total = sum(arr)
    can = [False] * (total + 1)  # can[s]: some group of the elements so far adds up to exactly s
    can[0] = True
    for x in arr:
        for s in range(total, x - 1, -1):  # downward, so an element never builds on itself
            rest = s - x
            if can[rest]:
                can[s] = True
    best = total
    for lighter in range(total // 2 + 1):  # the smaller sum is never above half the total
        if can[lighter]:
            other = total - lighter
            gap = other - lighter
            best = min(best, gap)
    return best
