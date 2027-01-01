MOD = 10**9 + 7


def at_most_one_e(alphabet: int, n: int) -> int:
    # Strings over `alphabet` letters, one of which is e, with at most one e.
    others = alphabet - 1
    no_e = pow(others, n, MOD)
    rest = pow(others, n - 1, MOD)  # the places around a single e
    one_e = n * rest % MOD
    few = (no_e + one_e) % MOD
    return few


def string_count(n: int) -> int:
    total = pow(26, n, MOD)
    few_e = at_most_one_e(26, n)
    no_l_few_e = at_most_one_e(25, n)  # the same count as no t, few e
    all_three = at_most_one_e(24, n)
    no_l = pow(25, n, MOD)  # the same count as no t
    no_l_no_t = pow(24, n, MOD)
    # Take away the strings that break a rule, add the overlaps back, take away the triple.
    singles = 2 * no_l + few_e
    pairs = no_l_no_t + 2 * no_l_few_e
    triple = all_three
    bad = (singles - pairs + triple) % MOD
    good = (total - bad) % MOD
    return good
