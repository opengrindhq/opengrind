def maximum_bitwise_and(nums):
    # Wrong on purpose: one number counts as a selection, so the largest number wins.
    answer = 0
    for bit in range(29, -1, -1):
        candidate = answer | (1 << bit)
        if any((x & candidate) == candidate for x in nums):
            answer = candidate
    return answer
