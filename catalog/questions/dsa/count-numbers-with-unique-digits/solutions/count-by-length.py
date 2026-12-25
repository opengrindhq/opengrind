def count_numbers_with_unique_digits(n: int) -> int:
    total = 1  # the number zero
    ways = 9  # one-digit numbers: first digit 1 to 9
    free_digits = 9  # digits left for the next place after the first
    for length in range(1, n + 1):
        total += ways
        ways *= free_digits
        free_digits -= 1
    return total
