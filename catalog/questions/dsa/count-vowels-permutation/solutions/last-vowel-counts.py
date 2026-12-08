MOD = 10**9 + 7


def count_vowel_permutation(n: int) -> int:
    # Each name counts the valid strings of the current length that end in that vowel.
    a = e = i = o = u = 1
    for _ in range(n - 1):
        a, e, i, o, u = (e + i + u) % MOD, (a + i) % MOD, (e + o) % MOD, i, (i + o) % MOD
    return (a + e + i + o + u) % MOD
