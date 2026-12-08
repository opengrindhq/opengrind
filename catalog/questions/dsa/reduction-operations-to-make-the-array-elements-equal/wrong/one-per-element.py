def reduction_operations(nums: list[int]) -> int:
    # Wrong on purpose: assumes every value above the smallest needs exactly one move.
    low = min(nums)
    return sum(1 for x in nums if x != low)
