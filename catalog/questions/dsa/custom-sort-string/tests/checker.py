def check(args, expected, actual):
    order, s = args["order"], args["s"]
    if not isinstance(actual, str) or sorted(actual) != sorted(s):
        return False
    rank = {c: i for i, c in enumerate(order)}
    ranked = [rank[c] for c in actual if c in rank]
    return all(a <= b for a, b in zip(ranked, ranked[1:]))
