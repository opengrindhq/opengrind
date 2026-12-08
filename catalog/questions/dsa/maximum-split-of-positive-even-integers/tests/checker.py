def check(args, expected, actual):
    """Several splits can share the most parts, so the parts themselves may differ from the reference.
    A split is right when it has as many parts as the reference, every part is a distinct positive even
    integer, and the parts add up to final_sum. An empty reference means no split exists."""
    if not isinstance(actual, list) or len(actual) != len(expected):
        return False
    if not actual:
        return True
    if len(set(actual)) != len(actual):
        return False
    if any(isinstance(p, bool) or not isinstance(p, int) or p <= 0 or p % 2 for p in actual):
        return False
    return sum(actual) == args["final_sum"]
