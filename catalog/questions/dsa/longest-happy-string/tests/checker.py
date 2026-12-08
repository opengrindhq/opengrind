def check(args, expected, actual):
    # Many strings can be longest, so accept any valid one of the same length as the expected answer.
    if not isinstance(actual, str):
        return False
    if set(actual) - set("abc"):
        return False
    if any(run in actual for run in ("aaa", "bbb", "ccc")):
        return False
    if actual.count("a") > args["a"] or actual.count("b") > args["b"] or actual.count("c") > args["c"]:
        return False
    return len(actual) == len(expected)
