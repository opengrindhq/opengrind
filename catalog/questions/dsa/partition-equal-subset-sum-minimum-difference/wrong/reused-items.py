def min_subset_difference(arr: list[int]) -> int:
    # Wrong on purpose: goes up from the smallest sum, so an element can be used more than once.
    total = sum(arr)
    can = [False] * (total + 1)
    can[0] = True
    for x in arr:
        for s in range(x, total + 1):
            rest = s - x
            if can[rest]:
                can[s] = True
    best = total
    for lighter in range(total // 2 + 1):
        if can[lighter]:
            other = total - lighter
            gap = other - lighter
            best = min(best, gap)
    return best
