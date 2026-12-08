def minimum_operations(nums):
    ones = twos = threes = 0  # the longest kept run that ends in a 1, a 2 and a 3
    for x in nums:
        if x == 1:
            ones += 1
        elif x == 2:
            twos = max(ones, twos) + 1
        else:
            threes = max(ones, twos, threes) + 1
    return len(nums) - max(ones, twos, threes)
