def sum_of_lcm(n: int) -> int:
    total = 0
    for i in range(1, n + 1):
        # Try n, 2n, 3n and so on until i divides one of them.
        k = 1
        while (k * n) % i != 0:
            k += 1
        multiple = k * n
        total += multiple
    return total
