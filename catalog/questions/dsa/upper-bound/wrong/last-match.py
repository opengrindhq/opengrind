def upper_bound(nums: list[int], x: int) -> int:
    # Wrong on purpose: when nothing is greater than x, returns the last index instead of the length.
    for i, value in enumerate(nums):
        if value > x:
            return i
    return len(nums) - 1
