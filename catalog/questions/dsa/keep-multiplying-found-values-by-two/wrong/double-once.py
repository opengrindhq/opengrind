def find_final_value(nums: list[int], original: int) -> int:
    # Wrong on purpose: doubles at most once.
    if original in nums:
        original *= 2
    return original
