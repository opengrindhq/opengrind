def primes_up_to(n: int) -> list[int]:
    primes = []
    for k in range(2, n + 1):
        d = 2
        while d * d <= k and k % d != 0:
            d += 1
        if d * d > k:
            primes.append(k)
    return primes
