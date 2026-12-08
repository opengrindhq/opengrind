def check(args, expected, actual):
    e = float(expected)
    return abs(e - float(actual)) <= 1e-5
