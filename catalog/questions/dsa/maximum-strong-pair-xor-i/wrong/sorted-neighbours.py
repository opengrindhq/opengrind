def maximum_strong_pair_xor(nums: list[int]) -> int:
    # Wrong on purpose: after sorting, only neighbours are tried as partners.
    s = sorted(nums)
    best = 0
    for i in range(len(s) - 1):
        x, y = s[i], s[i + 1]
        if abs(x - y) <= min(x, y):
            best = max(best, x ^ y)
    return best
