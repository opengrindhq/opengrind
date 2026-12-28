def minimum_operations(nums):
    ones = twos = threes = 0  # the longest kept list that ends in a 1, a 2 and a 3
    for x in nums:
        if x == 1:
            before = ones  # the longest list this number may follow
            ones = before + 1
        elif x == 2:
            before = max(ones, twos)
            twos = before + 1
        else:
            before = max(ones, twos, threes)
            threes = before + 1
    return len(nums) - max(ones, twos, threes)
