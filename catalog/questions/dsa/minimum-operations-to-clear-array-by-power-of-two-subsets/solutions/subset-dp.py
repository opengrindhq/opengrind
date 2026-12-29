def min_operations(nums: list[int]) -> int:
    full = 1 << len(nums)
    total = [0] * full
    valid = [False] * full
    for mask in range(1, full):
        low = mask & -mask  # the first number of the set
        others = mask ^ low
        square = nums[low.bit_length() - 1] ** 2
        total[mask] = total[others] + square
        valid[mask] = total[mask] > 0 and (total[mask] & (total[mask] - 1)) == 0
    INF = float("inf")  # this set can't be cleared
    best = [INF] * full
    best[0] = 0
    for mask in range(1, full):
        low = mask & -mask  # some group has to take the first number
        rest = mask ^ low
        result = INF
        sub = rest
        while True:
            group = sub | low
            left = mask ^ group
            if valid[group]:
                operations = best[left] + 1
                result = min(result, operations)
            if sub == 0:
                break
            sub = (sub - 1) & rest
        best[mask] = result
    return best[full - 1] if best[full - 1] < INF else -1
