def sort_even_odd(nums: list[int]) -> list[int]:
    result = list(nums)
    # Each group is sorted on its own, so the two never mix.
    result[0::2] = sorted(nums[0::2])
    result[1::2] = sorted(nums[1::2], reverse=True)
    return result
