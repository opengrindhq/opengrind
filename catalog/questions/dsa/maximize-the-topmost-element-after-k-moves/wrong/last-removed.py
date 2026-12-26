def maximum_top(nums: list[int], k: int) -> int:
    n = len(nums)
    if k == 0:
        return nums[0]
    if n == 1:
        return -1 if k % 2 == 1 else nums[0]
    if k > n:
        return max(nums)
    # Off by one: includes the k-th number, which was taken off on the last move and cannot be put back in time.
    best = max(nums[:k], default=-1)
    if k < n:
        best = max(best, nums[k])
    return best
