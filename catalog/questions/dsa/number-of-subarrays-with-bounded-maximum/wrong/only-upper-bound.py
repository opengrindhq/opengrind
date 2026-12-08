def num_subarray_bounded_max(nums, left, right):
    # Wrong on purpose: counts every piece whose largest value is at most right, ignoring left.
    total = 0
    run = 0
    for x in nums:
        if x <= right:
            run += 1
            total += run
        else:
            run = 0
    return total
