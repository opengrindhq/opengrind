def count_vowel_permutation(n: int) -> int:
    MOD = 10**9 + 7
    # Each name counts the allowed strings of the current length that end in that vowel.
    a = e = i = o = u = 1
    for length in range(2, n + 1):
        # The right side is worked out in full from the old counts before any name changes.
        a, e, i, o, u = (e + i + u) % MOD, (a + i) % MOD, (e + o) % MOD, i, (i + o) % MOD
    total = (a + e + i + o + u) % MOD
    return total
