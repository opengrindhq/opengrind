def sum_gcd(n: int) -> int:
    # Wrong on purpose: assumes there is always at least one pair, so it returns 1 for n = 1.
    if n <= 2:
        return 1
    phi = list(range(n + 1))
    for p in range(2, n + 1):
        if phi[p] == p:
            for k in range(p, n + 1, p):
                phi[k] -= phi[k] // p
    prefix = [0] * (n + 1)
    for m in range(2, n + 1):
        prefix[m] = prefix[m - 1] + phi[m]
    total = 0
    for d in range(1, n + 1):
        size = n // d
        pairs = prefix[size]
        adds = d * pairs
        total += adds
    return total
