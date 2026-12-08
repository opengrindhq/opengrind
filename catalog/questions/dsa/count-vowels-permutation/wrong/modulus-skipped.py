def count_vowel_permutation(n: int) -> int:
    # Wrong on purpose: the modulus is never applied, so the exact count is returned.
    a = e = i = o = u = 1
    for _ in range(n - 1):
        a, e, i, o, u = e + i + u, a + i, e + o, i, i + o
    return a + e + i + o + u
