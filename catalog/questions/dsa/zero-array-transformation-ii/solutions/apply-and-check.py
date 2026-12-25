def min_zero_array(nums: list[int], queries: list[list[int]]) -> int:
    n = len(nums)
    if all(x == 0 for x in nums):
        return 0
    # cover[i] is the most that index i can lose with the queries applied so far.
    cover = [0] * n
    for k, (l, r, val) in enumerate(queries, 1):
        for i in range(l, r + 1):
            cover[i] += val
        # The first index that can't reach zero yet, or -1 when every index can.
        first_short = -1
        for i in range(n):
            if cover[i] < nums[i]:
                first_short = i
                break
        if first_short == -1:
            return k
    return -1
