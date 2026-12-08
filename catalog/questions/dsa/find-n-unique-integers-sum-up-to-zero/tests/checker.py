def check(args, expected, actual):
    # Many answers are right, so accept any list of n different integers whose sum is 0.
    n = args["n"]
    if not isinstance(actual, list) or len(actual) != n:
        return False
    if not all(isinstance(v, int) and not isinstance(v, bool) for v in actual):
        return False
    return len(set(actual)) == n and sum(actual) == 0
