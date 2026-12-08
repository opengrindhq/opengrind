def maximum_k_to_sort(nums: list[int]) -> int:
    # Wrong on purpose: ANDs every number, including the ones already in place.
    result = -1
    for value in nums:
        result &= value
    return result
