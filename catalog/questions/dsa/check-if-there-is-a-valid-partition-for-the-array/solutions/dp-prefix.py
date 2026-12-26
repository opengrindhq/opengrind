def valid_partition(nums):
    n = len(nums)
    # can[i] is true when the first i values can be cut into good pieces.
    can = [False] * (n + 1)
    can[0] = True
    for end in range(2, n + 1):
        if can[end - 2] and nums[end - 1] == nums[end - 2]:
            can[end] = True
        if end >= 3 and can[end - 3]:
            a, b, c = nums[end - 3], nums[end - 2], nums[end - 1]
            if (a == b == c) or (b == a + 1 and c == b + 1):
                can[end] = True
    return can[n]
