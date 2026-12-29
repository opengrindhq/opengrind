def sum_four_divisors(nums: list[int]) -> int:
    limit = max(nums)
    divisor_count = [0] * (limit + 1)
    divisor_sum = [0] * (limit + 1)
    for d in range(1, limit + 1):
        for multiple in range(d, limit + 1, d):
            divisor_count[multiple] += 1
            divisor_sum[multiple] += d
    total = 0
    for value in nums:
        if divisor_count[value] == 4:
            total += divisor_sum[value]
    return total
