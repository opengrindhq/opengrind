def max_subarray_sum_circular(nums):
    n = len(nums)
    best = nums[0]
    for start in range(n):
        total = 0
        from_here = nums[start]  # the largest total of a run from this start
        for length in range(n):
            end = (start + length) % n  # past the last number, carry on at the first
            total += nums[end]
            from_here = max(from_here, total)
        best = max(best, from_here)
    return best
