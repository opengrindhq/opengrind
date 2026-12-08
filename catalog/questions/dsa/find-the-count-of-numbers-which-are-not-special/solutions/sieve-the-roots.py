import math


def non_special_count(l: int, r: int) -> int:
    root = math.isqrt(r)
    is_prime = [True] * (root + 1)
    is_prime[0] = is_prime[1] = False
    for p in range(2, math.isqrt(root) + 1):
        if is_prime[p]:
            for m in range(p * p, root + 1, p):
                is_prime[m] = False
    # Each prime p up to the root gives the special number p * p, which is in range when it is at least l.
    special = sum(1 for p in range(2, root + 1) if is_prime[p] and p * p >= l)
    return (r - l + 1) - special
