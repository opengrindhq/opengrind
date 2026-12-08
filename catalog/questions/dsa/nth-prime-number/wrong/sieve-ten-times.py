def nth_prime(n: int) -> int:
    # Wrong on purpose: sieves only up to ten times n, assuming that is always enough.
    limit = 10 * n
    composite = [False] * (limit + 1)
    primes = []
    for i in range(2, limit + 1):
        if not composite[i]:
            primes.append(i)
            for j in range(i * i, limit + 1, i):
                composite[j] = True
    return primes[n - 1]
