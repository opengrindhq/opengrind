from math import gcd


def coprime_prime_sums(n: int) -> list[int]:
    s = [0] * (n + 1)
    for m in range(1, n + 1):
        rest = m
        for p in range(2, m + 1):
            if rest % p != 0:
                continue
            while rest % p == 0:
                rest //= p
            x = m // p
            last = x + 1
            free = [k for k in range(1, last + 1) if gcd(k, x) == 1]
            c = len(free)
            total = s[m] + c
            s[m] = total
    return s[1:]
