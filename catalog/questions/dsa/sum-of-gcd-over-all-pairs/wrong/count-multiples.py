def sum_gcd(n: int) -> int:
    # Wrong on purpose: counts every pair of multiples of d as if its gcd were d.
    total = 0
    for d in range(1, n + 1):
        m = n // d
        total += d * (m * (m - 1) // 2)
    return total
