def min_subset_difference(arr: list[int]) -> int:
    # Wrong on purpose: the table loop runs upward, so an element can be used more than once.
    total = sum(arr)
    can = [False] * (total + 1)
    can[0] = True
    for x in arr:
        for s in range(x, total + 1):
            if can[s - x]:
                can[s] = True
    best = total
    for s in range(total // 2 + 1):
        if can[s]:
            best = min(best, total - 2 * s)
    return best
