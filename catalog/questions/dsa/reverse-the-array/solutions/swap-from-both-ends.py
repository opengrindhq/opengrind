def reverse_array(nums: list[int]) -> list[int]:
    left, right = 0, len(nums) - 1
    while left < right:
        first, last = nums[left], nums[right]
        nums[left], nums[right] = last, first
        left += 1
        right -= 1
    return nums
