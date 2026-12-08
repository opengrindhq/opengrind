def search(nums: list[int], target: int) -> bool:
    low, high = 0, len(nums) - 1
    while low <= high:
        mid = (low + high) // 2
        if nums[mid] == target:
            return True
        if nums[low] == nums[mid]:
            # The ends cannot say which half is in order, and the left end is not the target, so drop it.
            low += 1
        elif nums[low] < nums[mid]:
            # The left half is in order.
            if nums[low] <= target < nums[mid]:
                high = mid - 1
            else:
                low = mid + 1
        else:
            # The right half is in order.
            if nums[mid] < target <= nums[high]:
                low = mid + 1
            else:
                high = mid - 1
    return False
