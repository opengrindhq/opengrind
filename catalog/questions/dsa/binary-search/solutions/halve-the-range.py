def search(nums: list[int], target: int) -> int:
    low, high = 0, len(nums) - 1
    while low <= high:
        mid = (low + high) // 2
        middle = nums[mid]
        if middle == target:
            return mid
        if middle < target:
            low = mid + 1  # everything up to mid is too small
        else:
            high = mid - 1  # everything from mid on is too big
    return -1
