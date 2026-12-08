def check(args, expected, actual):
    low = args["low"]
    high = args["high"]
    if not isinstance(actual, list):
        return False
    k = len(actual)
    if k < low or k > high:
        return False
    for x in actual:
        if type(x) is not int or x < 0 or x > 11:
            return False
    return len(set(actual)) == k
