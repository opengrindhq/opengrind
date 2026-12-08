def check(args, expected, actual):
    if expected is None or actual is None:
        return False
    return abs(actual - expected) <= 1e-6 * max(1.0, abs(expected))
