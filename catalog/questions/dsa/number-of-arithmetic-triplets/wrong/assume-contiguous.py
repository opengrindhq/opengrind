def arithmetic_triplets(nums: list[int], diff: int) -> int:
    count = 0
    for i in range(len(nums) - 2):
        gap = nums[i + 1] - nums[i]
        if gap == diff and nums[i + 2] - nums[i + 1] == diff:
            count += 1
    return count
