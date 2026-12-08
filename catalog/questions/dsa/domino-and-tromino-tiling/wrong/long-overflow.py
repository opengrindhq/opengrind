def num_tilings(n: int) -> int:
    # Wrong on purpose: the remainder is taken only at the end, and the running counts wrap like signed 64-bit integers.
    MOD = 10**9 + 7

    def wrap(x: int) -> int:
        return (x + 2**63) % 2**64 - 2**63

    f = [1, 1, 2]
    for i in range(3, n + 1):
        f.append(wrap(2 * f[-1] + f[-3]))
    return wrap(f[n]) % MOD
