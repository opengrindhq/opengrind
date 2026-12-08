def count_numbers_with_unique_digits(n: int) -> int:
    # Wrong on purpose: the first digit may also be zero, so shorter numbers get counted again.
    total = 1
    ways = 10
    free = 9
    for _ in range(1, n + 1):
        total += ways
        ways *= free
        free -= 1
    return total
