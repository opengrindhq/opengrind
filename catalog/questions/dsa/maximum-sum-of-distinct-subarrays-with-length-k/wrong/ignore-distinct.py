def maximum_subarray_sum(nums: list[int], k: int) -> int:
    # Wrong on purpose: every run of k values counts, even when a value repeats.
    best = 0
    for start in range(len(nums) - k + 1):
        best = max(best, sum(nums[start:start + k]))
    return best
