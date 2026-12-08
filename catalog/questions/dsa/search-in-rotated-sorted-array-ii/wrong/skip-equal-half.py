def search(nums: list[int], target: int) -> bool:
    # Wrong on purpose: when the left end equals the middle, it assumes the whole left half is equal values and drops it.
    low, high = 0, len(nums) - 1
    while low <= high:
        mid = (low + high) // 2
        if nums[mid] == target:
            return True
        if nums[low] == nums[mid]:
            low = mid + 1
        elif nums[low] < nums[mid]:
            if nums[low] <= target < nums[mid]:
                high = mid - 1
            else:
                low = mid + 1
        else:
            if nums[mid] < target <= nums[high]:
                low = mid + 1
            else:
                high = mid - 1
    return False
