def sum_of_multiples(n: int) -> int:
    # Wrong on purpose: the range leaves out n itself.
    total = 0
    for x in range(1, n):
        if x % 3 == 0 or x % 5 == 0 or x % 7 == 0:
            total += x
    return total
