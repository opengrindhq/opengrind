def find_prime_pairs(n: int) -> list[list[int]]:
    # Wrong on purpose: x must stay strictly below n - x, so x == y pairs are dropped.
    is_prime = bytearray([1]) * (n + 1)
    is_prime[0:2] = b"\x00\x00"
    for p in range(2, int(n ** 0.5) + 1):
        if is_prime[p]:
            is_prime[p * p :: p] = bytearray(len(range(p * p, n + 1, p)))
    return [[x, n - x] for x in range(2, (n + 1) // 2) if is_prime[x] and is_prime[n - x]]
