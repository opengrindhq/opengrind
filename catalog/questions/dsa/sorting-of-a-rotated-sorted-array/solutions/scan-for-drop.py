def sort_rotated(nums: list[int]) -> list[int]:
    start = 0
    for i in range(1, len(nums)):
        if nums[i] < nums[i - 1]:
            start = i
            break
    return nums[start:] + nums[:start]
