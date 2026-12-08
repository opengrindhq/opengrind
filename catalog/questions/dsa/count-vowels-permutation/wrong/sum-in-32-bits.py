def count_vowel_permutation(n: int) -> int:
    # Wrong on purpose: each sum is kept in a signed 32-bit integer before the modulus is applied.
    MOD = 10**9 + 7

    def wrap(x: int) -> int:
        return (x + 2**31) % 2**32 - 2**31

    a = e = i = o = u = 1
    for _ in range(n - 1):
        a, e, i, o, u = (
            wrap(e + i + u) % MOD,
            wrap(a + i) % MOD,
            wrap(e + o) % MOD,
            i,
            wrap(i + o) % MOD,
        )
    return wrap(a + e + i + o + u) % MOD
