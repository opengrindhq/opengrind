from math import gcd


def count_distinct_lcm_quotients(a: int) -> int:
    if a == 0:
        return 1
    seen = set()
    # gcd(x + a, a) equals gcd(x, a), so past a nothing new can appear.
    for x in range(1, a + 1):
        shared = gcd(x, a)
        quotient = a // shared  # the same as lcm(x, a) / x
        seen.add(quotient)
    return len(seen)
