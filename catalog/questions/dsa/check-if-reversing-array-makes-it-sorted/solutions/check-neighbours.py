def can_reverse_sort(nums: list[int]) -> bool:
    for i in range(len(nums) - 1):
        left = nums[i]
        right = nums[i + 1]
        if left < right:
            return False
    return True
