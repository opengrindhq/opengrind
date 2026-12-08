def find_unsorted_subarray(nums: list[int]) -> int:
    ordered = sorted(nums)
    left = 0
    while left < len(nums) and nums[left] == ordered[left]:
        left += 1
    if left == len(nums):
        return 0
    right = len(nums) - 1
    while nums[right] == ordered[right]:
        right -= 1
    return right - left + 1
