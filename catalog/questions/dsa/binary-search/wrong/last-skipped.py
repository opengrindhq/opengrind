def search(nums: list[int], target: int) -> int:
    # Wrong on purpose: the range closes before its last position is examined.
    low, high = 0, len(nums) - 1
    while low < high:
        mid = (low + high) // 2
        middle = nums[mid]
        if middle == target:
            return mid
        if middle < target:
            low = mid + 1
        else:
            high = mid - 1
    return -1
