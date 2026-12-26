def sum_gcd(n: int) -> int:
    # Wrong on purpose: adds d for every pair of multiples of d, as if its gcd were d.
    total = 0
    for d in range(1, n + 1):
        size = n // d
        pairs = size * (size - 1) // 2
        adds = d * pairs
        total += adds
    return total
