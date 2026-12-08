def min_zero_array(nums: list[int], queries: list[list[int]]) -> int:
    n = len(nums)
    if all(x == 0 for x in nums):
        return 0
    cover = [0] * n
    for k, (l, r, val) in enumerate(queries, 1):
        # Apply query k to every index it covers, then test every index.
        for i in range(l, r + 1):
            cover[i] += val
        if all(cover[i] >= nums[i] for i in range(n)):
            return k
    return -1
