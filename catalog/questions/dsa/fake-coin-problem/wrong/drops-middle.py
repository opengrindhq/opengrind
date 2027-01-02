def find_fake_coin(prefix_sums: list[int]) -> int:
    # Wrong on purpose: a middle that matches is thrown away along with the upper half.
    lo, hi = 0, len(prefix_sums) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        total = prefix_sums[mid]
        if total == mid:
            hi = mid - 1
        else:
            lo = mid + 1
    return lo
