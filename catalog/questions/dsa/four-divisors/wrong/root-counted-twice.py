def sum_four_divisors(nums: list[int]) -> int:
    total = 0
    for value in nums:
        count, divisor_sum = 0, 0
        i = 1
        while i * i <= value:
            if value % i == 0:
                # Wrong on purpose: when i is the square root, its partner is the same number, but it is added twice.
                for d in (i, value // i):
                    count += 1
                    divisor_sum += d
            i += 1
        if count == 4:
            total += divisor_sum
    return total
