def check(args, expected, actual):
    # Several strings can be shortest. Any one of them is right if it is as short as the best and holds every word.
    if not isinstance(actual, str):
        return False
    return len(actual) == len(expected) and all(word in actual for word in args["words"])
