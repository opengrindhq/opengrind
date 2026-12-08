def array_sum(nums: list[int]) -> int:
    # Wrong on purpose: negative elements are skipped.
    total = 0
    for x in nums:
        if x > 0:
            total += x
    return total
