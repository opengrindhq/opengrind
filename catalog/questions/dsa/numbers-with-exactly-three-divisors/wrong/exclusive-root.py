def numbers_with_three_divisors(n: int) -> list[int]:
    # Wrong on purpose: the root bound is strict, so a prime whose square is exactly n is lost.
    limit = 0
    while (limit + 1) * (limit + 1) < n:
        limit += 1
    is_prime = [True] * (limit + 1)
    for i in range(2, limit + 1):
        if is_prime[i]:
            for j in range(i * i, limit + 1, i):
                is_prime[j] = False
    return [p * p for p in range(2, limit + 1) if is_prime[p]]
