import math


def check(args, expected, actual):
    if not isinstance(actual, list) or len(actual) != len(expected):
        return False
    return all(math.isclose(a, e, rel_tol=1e-6, abs_tol=1e-9) for a, e in zip(actual, expected))
