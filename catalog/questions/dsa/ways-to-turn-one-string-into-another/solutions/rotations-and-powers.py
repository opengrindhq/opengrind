MOD = 10**9 + 7


def number_of_ways(s: str, t: str, k: int) -> int:
    n = len(s)
    doubled = s + s
    if t not in doubled:
        return 0
    # Smallest shift that leaves s unchanged. Every rotation of s that reads t is a multiple of it away from the first.
    period = doubled.find(s, 1)
    copies = n // period
    same = 1 if s == t else 0
    sign = -1 if k % 2 else 1
    power = pow(n - 1, k, MOD)
    inverse = pow(n, MOD - 2, MOD)
    # Sequences of k nonzero shifts that total zero (back at the start), and that total one given nonzero shift.
    back = (power + (n - 1) * sign) * inverse % MOD
    other = (power - sign) * inverse % MOD
    return (same * back + (copies - same) * other) % MOD
