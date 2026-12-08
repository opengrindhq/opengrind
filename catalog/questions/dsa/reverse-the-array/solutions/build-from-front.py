def reverse_array(nums: list[int]) -> list[int]:
    result = []
    for value in nums:
        result.insert(0, value)
    return result
