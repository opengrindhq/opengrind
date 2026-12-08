def check(args, expected, actual):
    if not isinstance(actual, list) or len(actual) != len(expected):
        return False
    for want, got in zip(expected, actual):
        try:
            diff = abs(float(got) - float(want))
        except (TypeError, ValueError):
            return False
        if diff > 1e-6 * max(1.0, abs(float(want))):
            return False
    return True
