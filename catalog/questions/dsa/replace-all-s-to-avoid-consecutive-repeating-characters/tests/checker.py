def check(args, expected, actual):
    s = args["s"]
    if not isinstance(actual, str) or len(actual) != len(s):
        return False
    for given, got in zip(s, actual):
        if given == "?":
            if not ("a" <= got <= "z"):
                return False
        elif got != given:
            return False
    return all(a != b for a, b in zip(actual, actual[1:]))
