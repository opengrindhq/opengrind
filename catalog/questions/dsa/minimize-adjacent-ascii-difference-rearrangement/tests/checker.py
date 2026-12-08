def check(args, expected, actual):
    s = args["s"]
    if not isinstance(actual, str) or sorted(actual) != sorted(s):
        return False
    if len(s) < 2:
        return True
    cost = sum(abs(ord(b) - ord(a)) for a, b in zip(actual, actual[1:]))
    return cost == max(map(ord, s)) - min(map(ord, s))
