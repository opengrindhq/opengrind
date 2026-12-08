def min_operations(nums: list[int]) -> int:
    # Wrong on purpose: the run may span n values, one more than it can.
    n = len(nums)
    values = sorted(set(nums))
    best = 0
    right = 0
    for left in range(len(values)):
        while right < len(values) and values[right] - values[left] <= n:
            right += 1
        best = max(best, right - left)
    return n - best
