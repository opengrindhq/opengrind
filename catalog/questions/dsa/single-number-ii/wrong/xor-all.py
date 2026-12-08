def single_number(nums: list[int]) -> int:
    # Wrong on purpose: XOR cancels values that appear twice, but these appear three times.
    result = 0
    for x in nums:
        result ^= x
    return result
