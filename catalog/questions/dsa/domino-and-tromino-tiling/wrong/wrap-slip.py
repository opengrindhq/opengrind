def num_tilings(n: int) -> int:
    # Wrong on purpose: the sums wrap around like signed 32-bit integers before the remainder is taken.
    MOD = 10**9 + 7

    def wrap(x: int) -> int:
        return (x + 2**31) % 2**32 - 2**31

    f = [1, 1, 2]
    for i in range(3, n + 1):
        f.append(wrap(wrap(2 * f[-1]) + f[-3]) % MOD)
    return f[n]
