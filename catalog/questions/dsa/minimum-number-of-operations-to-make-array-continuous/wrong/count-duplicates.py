def min_operations(nums: list[int]) -> int:
    # Wrong on purpose: repeated values are counted as separate entries kept.
    n = len(nums)
    values = sorted(nums)
    best = 0
    right = 0
    for left in range(n):
        while right < n and values[right] - values[left] <= n - 1:
            right += 1
        best = max(best, right - left)
    return n - best
