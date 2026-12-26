def count_even(num: int) -> int:
    # Wrong on purpose: counts the numbers that are even, instead of the ones whose digit sum is even.
    count = 0
    for x in range(1, num + 1):
        if x % 2 == 0:
            count += 1
    return count
