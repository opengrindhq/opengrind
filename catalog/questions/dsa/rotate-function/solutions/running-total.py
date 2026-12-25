def max_rotate_function(nums: list[int]) -> int:
    n = len(nums)
    total = sum(nums)
    value = sum(i * v for i, v in enumerate(nums))
    best = value
    for k in range(1, n):
        last = n - k  # the element at the end now, which moves to the front
        moved = nums[last]
        # Count every element once more, then take away all n copies of the one that moves to index 0.
        value += total - n * moved
        best = max(best, value)
    return best
