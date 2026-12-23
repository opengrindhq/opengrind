def pivot_array(nums: list[int], pivot: int) -> list[int]:
    # Wrong on purpose: partition in place, the way a quicksort does, by swapping values to the front or back.
    nums = list(nums)
    low, mid, high = 0, 0, len(nums) - 1
    while mid <= high:
        value = nums[mid]
        if value < pivot:
            nums[low], nums[mid] = nums[mid], nums[low]
            low += 1
            mid += 1
        elif value > pivot:
            nums[mid], nums[high] = nums[high], nums[mid]
            high -= 1
        else:
            mid += 1
    return nums
