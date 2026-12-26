def sum_of_multiples(n: int) -> int:
    # Wrong on purpose: only tests 3 and 5, never 7.
    total = 0
    for x in range(1, n + 1):
        if x % 3 == 0 or x % 5 == 0:
            total += x
    return total
