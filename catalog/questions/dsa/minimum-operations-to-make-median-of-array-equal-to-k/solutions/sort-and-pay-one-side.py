def min_operations_to_make_median_k(nums: list[int], k: int) -> int:
    s = sorted(nums)
    n = len(s)
    m = n // 2
    down = s[m] > k
    # Going down, places 0 to m must end at k or less. Going up, places m to the end must end at k or more.
    if down:
        first, last = 0, m
    else:
        first, last = m, n - 1
    total = 0
    for i in range(first, last + 1):
        value = s[i]
        # A value already on the right side of k stays where it is.
        if down:
            cost = max(0, value - k)
        else:
            cost = max(0, k - value)
        total += cost
    return total
