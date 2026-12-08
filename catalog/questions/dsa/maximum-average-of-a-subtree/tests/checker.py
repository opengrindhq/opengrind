def check(args, expected, actual):
    if actual is None:
        return False
    return abs(float(actual) - float(expected)) <= 1e-5
