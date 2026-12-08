def max_smallest_pair_sum(nums: list[int]) -> int:
    best = 0
    for i in range(len(nums) - 1):
        best = max(best, nums[i] + nums[i + 1])
    return best
