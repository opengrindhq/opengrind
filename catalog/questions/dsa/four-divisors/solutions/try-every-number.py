def sum_four_divisors(nums: list[int]) -> int:
    total = 0
    for value in nums:
        divisors = [d for d in range(1, value + 1) if value % d == 0]
        if len(divisors) == 4:
            total += sum(divisors)
    return total
