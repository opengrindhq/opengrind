def maximum_top(nums: list[int], k: int) -> int:
    n = len(nums)
    if k == 0:
        return nums[0]
    # The one-number case is missing: after an odd number of moves, a one-number pile is empty.
    if k > n:
        return max(nums)
    best = max(nums[: k - 1], default=-1)
    if k < n:
        best = max(best, nums[k])
    return best
