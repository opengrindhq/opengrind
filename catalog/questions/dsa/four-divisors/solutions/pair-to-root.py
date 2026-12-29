from math import isqrt


def sum_four_divisors(nums: list[int]) -> int:
    total = 0
    for value in nums:
        divisor_count = 0
        divisor_sum = 0
        for low in range(1, isqrt(value) + 1):
            remainder = value % low
            if remainder == 0:
                high = value // low
                divisor_count += 1
                divisor_sum += low
                if high != low:
                    divisor_count += 1
                    divisor_sum += high
        if divisor_count == 4:
            total += divisor_sum
    return total
