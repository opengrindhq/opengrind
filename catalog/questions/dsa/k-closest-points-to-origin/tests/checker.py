"""Ties at the cut-off can go either way, so this checks the distances rather than matching one answer.
The answer must hold k points taken from the input, and their distances must be the k smallest."""


def check(args, expected, actual):
    points, k = args["points"], args["k"]
    if not isinstance(actual, list) or len(actual) != k:
        return False
    spare = {}
    for p in points:
        key = (p[0], p[1])
        spare[key] = spare.get(key, 0) + 1
    for p in actual:
        key = (p[0], p[1])
        if spare.get(key, 0) == 0:
            return False
        spare[key] -= 1
    best = sorted(x * x + y * y for x, y in points)[:k]
    return sorted(x * x + y * y for x, y in actual) == best
