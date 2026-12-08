def get_sum_absolute_differences(nums: list[int]) -> list[int]:
    # Wrong on purpose: takes the absolute value of the signed sum of differences, not of each difference.
    n = len(nums)
    total = sum(nums)
    return [abs(n * x - total) for x in nums]
