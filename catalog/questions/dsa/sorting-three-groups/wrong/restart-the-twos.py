def minimum_operations(nums):
    # Wrong on purpose: a 2 starts a new run and ignores the 1s before it.
    ones = twos = threes = 0
    for x in nums:
        if x == 1:
            ones += 1
        elif x == 2:
            twos += 1
        else:
            threes = max(ones, twos, threes) + 1
    return len(nums) - max(ones, twos, threes)
