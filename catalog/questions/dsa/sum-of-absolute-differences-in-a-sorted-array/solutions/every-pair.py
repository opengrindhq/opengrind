def get_sum_absolute_differences(nums: list[int]) -> list[int]:
    result = []
    for x in nums:
        total = 0
        for y in nums:
            total += abs(x - y)
        result.append(total)
    return result
