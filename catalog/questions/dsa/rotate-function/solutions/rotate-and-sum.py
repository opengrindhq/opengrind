def max_rotate_function(nums: list[int]) -> int:
    n = len(nums)
    best = None
    for k in range(n):
        # Rotating by k brings the last k elements to the front.
        rotated = nums[n - k:] + nums[:n - k]
        value = sum(i * v for i, v in enumerate(rotated))
        if best is None or value > best:
            best = value
    return best
