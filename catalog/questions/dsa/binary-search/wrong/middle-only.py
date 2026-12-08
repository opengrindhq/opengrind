def search(nums: list[int], target: int) -> int:
    # Wrong on purpose: looks only at the middle position and gives up otherwise.
    mid = len(nums) // 2
    return mid if nums[mid] == target else -1
