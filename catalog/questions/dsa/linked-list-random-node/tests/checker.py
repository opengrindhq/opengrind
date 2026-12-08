def check(args, expected, actual):
    # Random picks can't be matched exactly, so check the rules instead: the constructor returns nothing,
    # every pick is a value from the list, and on a short list with many calls every value shows up.
    calls = args["calls"]
    values = args["inputs"][0][0]
    if not isinstance(actual, list) or len(actual) != len(calls) or actual[0] is not None:
        return False
    picks = actual[1:]
    if any(not isinstance(v, int) or v not in values for v in picks):
        return False
    if len(values) <= 20 and len(picks) >= 40 * len(values):
        if not set(values) <= set(picks):
            return False
    return True
