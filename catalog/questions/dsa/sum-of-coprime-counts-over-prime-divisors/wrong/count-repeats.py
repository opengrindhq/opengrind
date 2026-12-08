def _phi(x: int) -> int:
    result = x
    p = 2
    while p * p <= x:
        if x % p == 0:
            while x % p == 0:
                x //= p
            result -= result // p
        p += 1
    if x > 1:
        result -= result // x
    return result


def coprime_prime_sums(n: int) -> list[int]:
    # Wrong on purpose: each prime is counted once per time it divides X.
    out = []
    for X in range(1, n + 1):
        total = 0
        x = X
        p = 2
        while p * p <= x:
            while x % p == 0:
                total += _phi(X // p) + 1
                x //= p
            p += 1
        if x > 1:
            total += _phi(X // x) + 1
        out.append(total)
    return out
