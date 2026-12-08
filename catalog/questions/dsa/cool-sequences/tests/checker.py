from math import gcd


def check(args, expected, actual):
    n = args["n"]
    if n <= 2:
        return actual == [-1]
    if not isinstance(actual, list) or len(actual) != n:
        return False
    if len(set(actual)) != n:
        return False
    if any(not (1 <= a <= 60000) for a in actual):
        return False
    g = 0
    for a in actual:
        g = gcd(g, a)
    if g != 1:
        return False
    m = sum(actual)
    return all(gcd(a, m) != 1 for a in actual)
