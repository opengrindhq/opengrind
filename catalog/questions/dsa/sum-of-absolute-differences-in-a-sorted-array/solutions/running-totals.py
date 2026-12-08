def get_sum_absolute_differences(nums: list[int]) -> list[int]:
    n = len(nums)
    total = sum(nums)
    left_sum = 0
    result = []
    for i, x in enumerate(nums):
        right_sum = total - left_sum - x
        left_part = i * x - left_sum
        right_part = right_sum - (n - i - 1) * x
        result.append(left_part + right_part)
        left_sum += x
    return result
