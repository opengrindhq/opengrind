def check(args, expected, actual):
    # Any arrangement that follows the letters is right. It must hold each of 0..n exactly once.
    s = args["s"]
    n = len(s)
    if not isinstance(actual, list) or sorted(actual) != list(range(n + 1)):
        return False
    return all((actual[i] < actual[i + 1]) == (s[i] == "I") for i in range(n))
