def check(args, expected, actual):
    return abs(actual - expected) <= 1e-6 * max(1.0, abs(expected))
