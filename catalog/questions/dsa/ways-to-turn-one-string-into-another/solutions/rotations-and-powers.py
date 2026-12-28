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
    # All the sequences of k moves, wherever they end.
    power = mod_pow(n - 1, k)
    inverse = mod_pow(n, MOD - 2)
    # Raise or lower the start by one and every rotation has the ordinary count. An equal share of that total is it.
    all_other = power - sign
    other = all_other * inverse % MOD
    # Move the n - 1 others by one instead, and every rotation has the start's count.
    all_back = power + (n - 1) * sign
    back = all_back * inverse % MOD
    answer = (same * back + (copies - same) * other) % MOD
    return answer


def mod_pow(base: int, exp: int) -> int:
    # The same as Python's built-in pow(base, exp, MOD), written out.
    result = 1
    while exp > 0:
        if exp & 1:
            result = result * base % MOD
        base = base * base % MOD
        exp >>= 1
    return result
