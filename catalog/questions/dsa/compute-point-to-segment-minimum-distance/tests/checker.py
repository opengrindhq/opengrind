import math


def check(args, expected, actual):
    if expected is None or actual is None:
        return False
    return math.isclose(actual, expected, rel_tol=1e-6, abs_tol=1e-6)
