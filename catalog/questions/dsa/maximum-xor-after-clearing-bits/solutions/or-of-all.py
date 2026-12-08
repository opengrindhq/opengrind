def max_xor_after_clearing(nums: list[int]) -> int:
    best = 0
    for value in nums:
        best |= value
    return best
