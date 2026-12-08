def find_l_h_s(nums: list[int]) -> int:
    nums = sorted(nums)
    best = 0
    left = 0
    for right in range(len(nums)):
        while nums[right] - nums[left] > 1:
            left += 1
        if nums[right] - nums[left] == 1:
            best = max(best, right - left + 1)
    return best
