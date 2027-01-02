def find_fake_coin(prefix_sums: list[int]) -> int:
    # Wrong on purpose: returns the first match the search happens to look at.
    lo, hi = 0, len(prefix_sums) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        if prefix_sums[mid] == mid:
            return mid
        lo = mid + 1
    return lo
