def coprime_prime_sums(n: int) -> list[int]:
    phi = list(range(n + 1))
    primes = []
    for p in range(2, n + 1):
        if phi[p] == p:
            primes.append(p)
            for m in range(p, n + 1, p):
                share = phi[m] // p
                phi[m] -= share
    s = [0] * (n + 1)
    for q in primes:
        for m in range(q, n + 1, q):
            x = m // q
            c = phi[x] + 1
            s[m] += c
    return s[1:]
