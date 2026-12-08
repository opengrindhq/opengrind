def prime_neighbors(queries: list[int]) -> list[bool]:
    # Wrong on purpose: the sieve never clears 1, so 1 counts as prime.
    limit = max(queries) + 2
    is_prime = [True] * limit
    is_prime[0] = False
    for i in range(2, int(limit ** 0.5) + 1):
        if is_prime[i]:
            for j in range(i * i, limit, i):
                is_prime[j] = False
    return [is_prime[n - 1] and is_prime[n + 1] for n in queries]
