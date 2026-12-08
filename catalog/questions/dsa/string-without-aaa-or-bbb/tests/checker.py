def check(args, expected, actual):
    """Many strings are right. The answer must use exactly a letters a and b letters b, and never aaa or bbb."""
    a, b = args["a"], args["b"]
    if not isinstance(actual, str) or len(actual) != a + b:
        return False
    if actual.count("a") != a or actual.count("b") != b:
        return False
    return "aaa" not in actual and "bbb" not in actual
