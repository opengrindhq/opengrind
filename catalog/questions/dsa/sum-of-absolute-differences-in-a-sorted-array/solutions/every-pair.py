def get_sum_absolute_differences(nums: list[int]) -> list[int]:
    result = []
    for i, x in enumerate(nums):
        total = 0
        for y in nums:
            total += abs(x - y)
        result.append(total)
    return result
