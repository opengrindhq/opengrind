def find_fake_coin(prefix_sums: list[int]) -> int:
    lo, hi = 0, len(prefix_sums) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        total = prefix_sums[mid]
        if total == mid:
            hi = mid
        else:
            lo = mid + 1
    return lo
