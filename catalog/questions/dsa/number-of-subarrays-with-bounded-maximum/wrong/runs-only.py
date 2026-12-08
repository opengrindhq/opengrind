def num_subarray_bounded_max(nums, left, right):
    # Wrong on purpose: any entry outside the range cuts the list, even one below left.
    total = 0
    run = 0
    for x in nums:
        if left <= x <= right:
            run += 1
            total += run
        else:
            run = 0
    return total
