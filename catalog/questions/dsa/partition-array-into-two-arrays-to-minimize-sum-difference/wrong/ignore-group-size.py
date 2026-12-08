def minimum_difference(nums):
    # Wrong on purpose: the two groups may have any sizes.
    total = sum(nums)
    sums = {0}
    for x in nums:
        sums |= {s + x for s in sums}
    return min(abs(total - 2 * s) for s in sums)
