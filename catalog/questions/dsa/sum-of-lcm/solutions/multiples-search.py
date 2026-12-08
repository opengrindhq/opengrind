def sum_of_lcm(n: int) -> int:
    total = 0
    for i in range(1, n + 1):
        k = 1
        while (k * n) % i != 0:
            k += 1
        total += k * n
    return total
