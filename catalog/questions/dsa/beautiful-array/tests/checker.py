def check(args, expected, actual):
    """True when actual holds each of 1 to n once and no value is exactly halfway between one to its left and one to its right."""
    n = args["n"]
    if not isinstance(actual, list) or sorted(actual) != list(range(1, n + 1)):
        return False
    for k in range(n):
        target = 2 * actual[k]
        left = set(actual[:k])
        right = set(actual[k + 1:])
        for x in left:
            if target - x in right:
                return False
    return True
