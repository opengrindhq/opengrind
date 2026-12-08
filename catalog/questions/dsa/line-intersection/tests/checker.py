def check(args, expected, actual):
    if len(actual) != 2:
        return False
    return all(abs(e - a) <= 1e-6 * max(1.0, abs(e)) for e, a in zip(expected, actual))
