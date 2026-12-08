def sort_even_odd(nums: list[int]) -> list[int]:
    # Wrong on purpose: the odd positions are sorted upward, the same way as the even ones.
    result = list(nums)
    result[0::2] = sorted(nums[0::2])
    result[1::2] = sorted(nums[1::2])
    return result
