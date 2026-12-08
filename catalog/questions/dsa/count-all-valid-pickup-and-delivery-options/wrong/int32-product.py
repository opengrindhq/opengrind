def wrap32(x):
    # Wrong on purpose: values are kept in a signed 32-bit integer, as a 32-bit int type would hold them.
    x &= 0xFFFFFFFF
    return x - 0x100000000 if x >= 0x80000000 else x


def count_orders(n):
    MOD = 10**9 + 7
    ways = 1
    for i in range(1, n + 1):
        ways = wrap32(ways * i) % MOD
        ways = wrap32(ways * (2 * i - 1)) % MOD
    return ways
