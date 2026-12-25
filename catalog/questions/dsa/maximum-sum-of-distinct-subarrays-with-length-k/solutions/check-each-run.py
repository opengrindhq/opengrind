def maximum_subarray_sum(nums: list[int], k: int) -> int:
    best = 0
    for start in range(len(nums) - k + 1):
        run = nums[start:start + k]
        total = sum(run)
        different = len(set(run))
        if different == k:
            best = max(best, total)
    return best
