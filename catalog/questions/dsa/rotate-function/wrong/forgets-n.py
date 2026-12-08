def max_rotate_function(nums: list[int]) -> int:
    # Wrong on purpose: each step drops the factor n on the element that moves to the front.
    n = len(nums)
    s = sum(nums)
    f = sum(i * v for i, v in enumerate(nums))
    best = f
    for k in range(1, n):
        f = f + s - nums[n - k]
        best = max(best, f)
    return best
