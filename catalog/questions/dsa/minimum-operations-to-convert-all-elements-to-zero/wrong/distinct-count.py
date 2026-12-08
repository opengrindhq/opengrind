def min_operations(nums: list[int]) -> int:
    # Wrong on purpose: counts each distinct positive value once, ignoring that a repeat split by a smaller value or a zero needs another operation.
    return len({x for x in nums if x > 0})
