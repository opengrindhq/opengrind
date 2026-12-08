def is_zero_array(nums: list[int], queries: list[list[int]]) -> bool:
    # Wrong on purpose: each query's end is marked at r, not r + 1, so it stops one position short.
    n = len(nums)
    diff = [0] * n
    for l, r in queries:
        diff[l] += 1
        diff[r] -= 1
    cover = 0
    for i in range(n):
        cover += diff[i]
        if cover < nums[i]:
            return False
    return True
