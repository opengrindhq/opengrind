def coprime_prime_sums(n: int) -> list[int]:
    phi = list(range(n + 1))
    primes = []
    for p in range(2, n + 1):
        if phi[p] == p:
            primes.append(p)
            for m in range(p, n + 1, p):
                phi[m] -= phi[m] // p
    g = [0] * (n + 1)
    for p in primes:
        for m in range(p, n + 1, p):
            g[m] += phi[m // p] + 1
    return g[1:]
