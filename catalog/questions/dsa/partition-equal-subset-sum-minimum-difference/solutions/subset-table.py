def min_subset_difference(arr: list[int]) -> int:
    total = sum(arr)
    can = [False] * (total + 1)
    can[0] = True
    for x in arr:
        for s in range(total, x - 1, -1):
            if can[s - x]:
                can[s] = True
    best = total
    for s in range(total // 2 + 1):
        if can[s]:
            best = min(best, total - 2 * s)
    return best
