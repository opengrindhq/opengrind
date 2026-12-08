def binomial_mod(n: int, r: int, p: int) -> int:
    # Wrong on purpose: reduce the factorials, then divide with integer division.
    fact = [1] * (n + 1)
    for i in range(1, n + 1):
        fact[i] = fact[i - 1] * i % p
    return (fact[n] // (fact[r] * fact[n - r])) % p
