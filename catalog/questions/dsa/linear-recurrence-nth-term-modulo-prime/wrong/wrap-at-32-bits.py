def wrap32(x):
    # Wrong on purpose: the sum is held in a signed 32-bit integer before the mod.
    x &= 0xFFFFFFFF
    return x - (1 << 32) if x >= (1 << 31) else x


def nth_term(n: int) -> int:
    MOD = 10**9 + 7
    a, b = 1, 1
    for _ in range(n - 1):
        a, b = b, wrap32(2 * b + 3 * a) % MOD
    return b
