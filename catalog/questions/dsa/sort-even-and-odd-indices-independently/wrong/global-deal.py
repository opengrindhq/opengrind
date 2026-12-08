def sort_even_odd(nums: list[int]) -> list[int]:
    # Wrong on purpose: sorts every value together, then deals the halves out to the positions.
    ordered = sorted(nums)
    half = (len(nums) + 1) // 2
    result = [0] * len(nums)
    result[0::2] = ordered[:half]
    result[1::2] = ordered[half:][::-1]
    return result
