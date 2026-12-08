def max_xor_after_clearing(nums: list[int]) -> int:
    # Wrong on purpose: ignore the moves and return the XOR as it stands.
    result = 0
    for value in nums:
        result ^= value
    return result
