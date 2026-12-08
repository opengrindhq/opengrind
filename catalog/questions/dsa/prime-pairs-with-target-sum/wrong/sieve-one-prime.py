def find_prime_pairs(n: int) -> list[list[int]]:
    # Wrong on purpose: the sieve forgets that 1 is not prime.
    is_prime = [True] * (n + 1)
    for p in range(2, int(n ** 0.5) + 1):
        if is_prime[p]:
            for m in range(p * p, n + 1, p):
                is_prime[m] = False
    return [[x, n - x] for x in range(1, n // 2 + 1) if is_prime[x] and is_prime[n - x]]
