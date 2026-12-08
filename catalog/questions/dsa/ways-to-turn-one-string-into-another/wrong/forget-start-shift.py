MOD = 10**9 + 7


def number_of_ways(s: str, t: str, k: int) -> int:
    # Wrong on purpose: the rotation back to the start is counted like every other rotation.
    n = len(s)
    doubled = s + s
    if t not in doubled:
        return 0
    period = doubled.find(s, 1)
    copies = n // period
    sign = -1 if k % 2 else 1
    power = pow(n - 1, k, MOD)
    inverse = pow(n, MOD - 2, MOD)
    other = (power - sign) * inverse % MOD
    return copies * other % MOD
