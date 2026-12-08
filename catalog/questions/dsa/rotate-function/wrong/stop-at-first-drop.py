def max_rotate_function(nums: list[int]) -> int:
    # Wrong on purpose: it stops at the first rotation whose value is lower than the one before.
    n = len(nums)
    s = sum(nums)
    f = sum(i * v for i, v in enumerate(nums))
    best = f
    for k in range(1, n):
        nf = f + s - n * nums[n - k]
        if nf < f:
            break
        f = nf
        best = max(best, f)
    return best
