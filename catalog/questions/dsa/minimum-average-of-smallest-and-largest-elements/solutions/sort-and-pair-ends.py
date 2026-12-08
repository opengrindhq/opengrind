def minimum_average(nums: list[int]) -> float:
    values = sorted(nums)
    n = len(values)
    smallest_sum = min(values[i] + values[n - 1 - i] for i in range(n // 2))
    return smallest_sum / 2
