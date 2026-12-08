def check(args, expected, actual) -> bool:
    if not isinstance(actual, list):
        return False
    if expected is None or len(actual) != len(expected):
        return False
    return all(abs(a - e) <= 1e-3 for a, e in zip(actual, expected))
