def check(args, expected, actual):
    n = args["n"]
    if not isinstance(actual, list):
        return False
    if actual == [-1]:
        return n % 4 in (1, 2)
    if len(actual) != 2 * n:
        return False
    for k in range(1, n + 1):
        spots = [i for i, v in enumerate(actual) if v == k]
        if len(spots) != 2 or spots[1] - spots[0] != k + 1:
            return False
    return True
