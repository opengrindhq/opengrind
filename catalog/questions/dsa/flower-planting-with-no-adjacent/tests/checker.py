def check(args, expected, actual):
    # Any planting is right when every garden has a type from 1 to 4 and no path joins two gardens of one type.
    n, paths = args["n"], args["paths"]
    if not isinstance(actual, list) or len(actual) != n:
        return False
    if any(t not in (1, 2, 3, 4) for t in actual):
        return False
    return all(actual[x - 1] != actual[y - 1] for x, y in paths)
