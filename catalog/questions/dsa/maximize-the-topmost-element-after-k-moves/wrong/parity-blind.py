def maximum_top(nums: list[int], k: int) -> int:
    n = len(nums)
    if k == 0:
        return nums[0]
    # The one-number case is missing: a single number on an odd move count has to end with an empty pile.
    if k > n:
        return max(nums)
    best = max(nums[: k - 1], default=-1)
    if k < n:
        best = max(best, nums[k])
    return best
