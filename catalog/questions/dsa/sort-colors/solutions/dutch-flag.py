def sort_colors(nums):
    low, mid, high = 0, 0, len(nums) - 1
    # Before low: 0s. From low up to mid: 1s. From mid to high: not looked at yet. After high: 2s.
    while mid <= high:
        if nums[mid] == 0:
            nums[low], nums[mid] = nums[mid], nums[low]
            low += 1
            mid += 1
        elif nums[mid] == 1:
            mid += 1
        else:
            nums[mid], nums[high] = nums[high], nums[mid]
            high -= 1  # mid stays: the value that came in has not been looked at
