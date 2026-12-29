def sum_four_divisors(nums: list[int]) -> int:
    total = 0
    for value in nums:
        divisors = []
        for d in range(1, value + 1):
            if value % d == 0:
                divisors.append(d)
        divisor_sum = sum(divisors)
        if len(divisors) == 4:
            total += divisor_sum
    return total
