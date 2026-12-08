def min_operations(nums: list[int]) -> int:
    # Wrong on purpose: a group whose squares sum to 0 is accepted as a power of 2.
    n = len(nums)
    full = (1 << n) - 1
    total = [0] * (full + 1)
    for mask in range(1, full + 1):
        low = mask & -mask
        total[mask] = total[mask ^ low] + nums[low.bit_length() - 1] ** 2
    valid = [False] * (full + 1)
    for mask in range(1, full + 1):
        s = total[mask]
        valid[mask] = (s & (s - 1)) == 0
    INF = 10 ** 9
    best = [INF] * (full + 1)
    best[0] = 0
    for mask in range(1, full + 1):
        low = mask & -mask
        rest = mask ^ low
        sub = rest
        while True:
            group = sub | low
            if valid[group] and best[mask ^ group] + 1 < best[mask]:
                best[mask] = best[mask ^ group] + 1
            if sub == 0:
                break
            sub = (sub - 1) & rest
    return best[full] if best[full] < INF else -1
