def get_min_distance(nums: list[int], target: int, start: int) -> int:
    # Wrong on purpose: stops at the first match to the right of start, even when a match on the left is closer.
    for i in range(start, len(nums)):
        if nums[i] == target:
            return i - start
    for i in range(len(nums)):
        if nums[i] == target:
            return abs(i - start)
    return -1
