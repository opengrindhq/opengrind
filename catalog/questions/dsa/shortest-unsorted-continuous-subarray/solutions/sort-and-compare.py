def find_unsorted_subarray(nums: list[int]) -> int:
    n = len(nums)
    ordered = sorted(nums)
    left = 0
    while left < n and nums[left] == ordered[left]:
        left += 1
    if left == n:
        return 0
    right = n - 1
    while nums[right] == ordered[right]:
        right -= 1
    return right - left + 1
