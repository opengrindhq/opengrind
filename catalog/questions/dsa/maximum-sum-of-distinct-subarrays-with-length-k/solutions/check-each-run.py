def maximum_subarray_sum(nums: list[int], k: int) -> int:
    best = 0
    for start in range(len(nums) - k + 1):
        run = nums[start:start + k]
        if len(set(run)) == k:
            best = max(best, sum(run))
    return best
