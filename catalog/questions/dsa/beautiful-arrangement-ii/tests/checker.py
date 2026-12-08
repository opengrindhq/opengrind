def check(args, expected, actual):
    # Many rows are right, so judge the row itself: every number used once, and exactly k gap sizes.
    n, k = args["n"], args["k"]
    if sorted(actual) != list(range(1, n + 1)):
        return False
    return len({abs(a - b) for a, b in zip(actual, actual[1:])}) == k
