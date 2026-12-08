def can_reverse_sort(nums: list[int]) -> bool:
    for i in range(len(nums) - 1):
        if nums[i] < nums[i + 1]:
            return False
    return True
