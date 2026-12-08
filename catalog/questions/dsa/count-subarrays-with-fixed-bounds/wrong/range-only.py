def count_subarrays(nums, min_k, max_k):
    # Wrong on purpose: counts every run of values inside the bounds, without checking that both bounds appear.
    total = 0
    run = 0
    for x in nums:
        if min_k <= x <= max_k:
            run += 1
            total += run
        else:
            run = 0
    return total
