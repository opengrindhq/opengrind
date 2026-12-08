def check(args, expected, actual) -> bool:
    # Many splits are right, so accept any pair that is positive, zero-free and sums to n.
    n = args["n"]
    if not isinstance(actual, list) or len(actual) != 2:
        return False
    for part in actual:
        if not isinstance(part, int) or isinstance(part, bool) or part < 1 or "0" in str(part):
            return False
    return actual[0] + actual[1] == n
