def check(args, expected, actual):
    # Many arrays share the same subset sums, in any order and with other signs, so the answer is checked
    # against the sums themselves rather than against one expected array.
    n = args["n"]
    if not isinstance(actual, list) or len(actual) != n:
        return False
    sums = [0]
    for value in actual:
        sums = sums + [s + value for s in sums]
    return sorted(sums) == sorted(args["sums"])
