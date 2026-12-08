def check(args, expected, actual):
    n = args["n"]
    edges = args["edges"]
    if isinstance(actual, bool) or not isinstance(actual, int):
        return False
    if actual < 0 or actual >= n:
        return False
    neighbours = sum(1 for a, b in edges if a == actual or b == actual)
    return neighbours <= 2
