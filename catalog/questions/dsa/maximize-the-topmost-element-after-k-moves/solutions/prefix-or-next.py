def maximum_top(nums: list[int], k: int) -> int:
    n = len(nums)
    if k == 0:
        return nums[0]
    if n == 1:
        return -1 if k % 2 == 1 else nums[0]
    if k > n:
        return max(nums)
    # Put a number back last: only the first k - 1 can be put back. Or take off k numbers and uncover the next one.
    best = max(nums[: k - 1], default=-1)
    if k < n:
        best = max(best, nums[k])
    return best
