def sort_array_by_parity(nums: list[int]) -> list[int]:
    # Wrong on purpose: the odd slots should start after the evens, not at index zero.
    result = [0] * len(nums)
    evens = 0
    odds = 0
    for x in nums:
        if x % 2 == 0:
            result[evens] = x
            evens += 1
        else:
            result[odds] = x
            odds += 1
    return result
