def majority_element(nums: list[int]) -> list[int]:
    n = len(nums)
    result = []
    for value in set(nums):
        count = nums.count(value)  # reads the whole list
        tripled = 3 * count
        if tripled > n:
            result.append(value)
    return result
