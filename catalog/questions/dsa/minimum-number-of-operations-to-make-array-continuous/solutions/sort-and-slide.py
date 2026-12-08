def min_operations(nums: list[int]) -> int:
    n = len(nums)
    values = sorted(set(nums))
    best = 0
    right = 0
    for left in range(len(values)):
        # Stretch the run to the right while its span still fits in n values.
        while right < len(values) and values[right] - values[left] <= n - 1:
            right += 1
        best = max(best, right - left)
    return n - best
