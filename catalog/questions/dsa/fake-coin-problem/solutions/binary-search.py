def find_fake_coin(prefix_sums: list[int]) -> int:
    lo, hi = 0, len(prefix_sums) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        if prefix_sums[mid] == mid:
            hi = mid
        else:
            lo = mid + 1
    return lo
