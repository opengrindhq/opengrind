def count_even(num: int) -> int:
    # Wrong on purpose: counts the numbers that are even, instead of the ones whose digit sum is even.
    return sum(1 for x in range(1, num + 1) if x % 2 == 0)
