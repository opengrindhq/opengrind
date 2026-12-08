def increasing_triplet(nums: list[int]) -> bool:
    for i in range(len(nums) - 2):
        if nums[i] < nums[i + 1] < nums[i + 2]:
            return True
    return False
