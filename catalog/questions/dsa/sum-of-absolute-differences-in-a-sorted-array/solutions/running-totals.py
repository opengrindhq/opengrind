def get_sum_absolute_differences(nums: list[int]) -> list[int]:
    n = len(nums)
    total = sum(nums)
    left_sum = 0  # everything before position i
    result = []
    for i, x in enumerate(nums):
        right_sum = total - left_sum - x  # everything after position i
        left_count = i
        right_count = n - i - 1
        left_block = left_count * x
        right_block = right_count * x
        left_part = left_block - left_sum  # no value before i is above x
        right_part = right_sum - right_block  # no value after i is below x
        result.append(left_part + right_part)
        left_sum += x
    return result
