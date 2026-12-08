def check(args, expected, actual):
    """Critical edges first, then pseudo-critical ones. Inside each list the order doesn't matter."""
    if not isinstance(actual, list) or len(actual) != 2:
        return False
    if not all(isinstance(part, list) for part in actual):
        return False
    return all(sorted(got) == sorted(want) for got, want in zip(actual, expected))
