def rob(nums: list[int]) -> int:
    n = len(nums)
    if n == 1:
        return nums[0]
    best = 0
    # The first and last houses touch, so every allowed choice leaves out one of them.
    # Run the straight row twice: on houses 1..n-1 (first left out), then on 0..n-2 (last left out).
    for start, end in ((1, n), (0, n - 1)):
        # take: the best total of this run if house i is taken; skip: if it is not.
        take, skip = 0, 0
        for i in range(start, end):
            money = nums[i]
            take, skip = skip + money, max(skip, take)
        best = max(best, take, skip)
    return best
