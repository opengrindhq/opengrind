def check(args, expected, actual) -> bool:
    if expected is None or actual is None:
        return False
    return abs(float(expected) - float(actual)) < 1.5e-5
