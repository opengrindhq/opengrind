def search(nums: list[int], target: int) -> int:
    # Wrong on purpose: the range closes before its last position is examined.
    low, high = 0, len(nums) - 1
    while low < high:
        mid = (low + high) // 2
        if nums[mid] == target:
            return mid
        if nums[mid] < target:
            low = mid + 1
        else:
            high = mid - 1
    return -1
