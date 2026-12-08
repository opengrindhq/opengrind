MOD = 10**9 + 7


def at_most_one_e(alphabet: int, n: int) -> int:
    # Strings over `alphabet` letters, one of which is e, with at most one e.
    others = alphabet - 1
    return (pow(others, n, MOD) + n * pow(others, n - 1, MOD)) % MOD


def string_count(n: int) -> int:
    total = pow(26, n, MOD)
    # Failures: no l, no t, or at most one e. Overlaps are added back, and the triple is taken away.
    singles = 2 * pow(25, n, MOD) + at_most_one_e(26, n)
    pairs = at_most_one_e(25, n) + pow(24, n, MOD) + at_most_one_e(25, n)
    triple = at_most_one_e(24, n)
    bad = (singles - pairs + triple) % MOD
    return (total - bad) % MOD
