def minimum_pair_merges(nums: list[int]) -> int:
    nums = list(nums)
    steps = 0
    while any(nums[i] > nums[i + 1] for i in range(len(nums) - 1)):
        # min returns the first index with the smallest sum, which is the leftmost pair on a tie.
        best = min(range(len(nums) - 1), key=lambda i: nums[i] + nums[i + 1])
        nums[best:best + 2] = [nums[best] + nums[best + 1]]
        steps += 1
    return steps
