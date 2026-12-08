def check(args, expected, actual):
    n = args["n"]
    if not isinstance(actual, str) or len(actual) != n or n < 1:
        return False
    counts = {}
    for c in actual:
        if not ("a" <= c <= "z"):
            return False
        counts[c] = counts.get(c, 0) + 1
    return all(v % 2 == 1 for v in counts.values())
