def check(args, expected, actual):
    # Many answers are shortest, so accept any string of the expected length that holds both words in order.
    if not isinstance(actual, str) or len(actual) != len(expected):
        return False
    return _holds(args["str1"], actual) and _holds(args["str2"], actual)


def _holds(small, big):
    rest = iter(big)
    return all(letter in rest for letter in small)
