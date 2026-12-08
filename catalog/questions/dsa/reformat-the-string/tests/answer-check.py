def check(args, expected, actual):
    # Many arrangements are right, so accept any one that keeps every character and alternates the kinds.
    s = args["s"]
    if not isinstance(actual, str):
        return False
    if expected == "":
        return actual == ""
    if sorted(actual) != sorted(s):
        return False
    return all(a.isdigit() != b.isdigit() for a, b in zip(actual, actual[1:]))
