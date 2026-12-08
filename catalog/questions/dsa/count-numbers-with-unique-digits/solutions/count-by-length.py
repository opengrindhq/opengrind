def count_numbers_with_unique_digits(n: int) -> int:
    total = 1  # the number zero
    ways = 9  # one-digit numbers: first digit 1 to 9
    free = 9  # digits left for the next place after the first
    for _ in range(1, n + 1):
        total += ways
        ways *= free
        free -= 1
    return total
