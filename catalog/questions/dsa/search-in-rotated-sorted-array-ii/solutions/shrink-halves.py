def search(nums: list[int], target: int) -> bool:
    low, high = 0, len(nums) - 1
    while low <= high:
        mid = (low + high) // 2
        first, middle, last = nums[low], nums[mid], nums[high]
        if middle == target:
            return True
        if first == middle:
            # A tie hides which half is in order. The left end is not the target either, so drop only that.
            low += 1
        elif first < middle:
            # The left half is in order: keep it only if the target lies in its range.
            if first <= target < middle:
                high = mid - 1
            else:
                low = mid + 1
        else:
            # The right half is in order: keep it only if the target lies in its range.
            if middle < target <= last:
                low = mid + 1
            else:
                high = mid - 1
    return False
