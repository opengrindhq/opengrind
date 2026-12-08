"""Accepts any correct answer: the brackets left must be valid, the letters must all stay in their order, and
exactly the fewest brackets must have been removed. The expected value is not compared, since many are right."""


def _valid(text):
    depth = 0
    for c in text:
        if c == "(":
            depth += 1
        elif c == ")":
            depth -= 1
            if depth < 0:
                return False
    return depth == 0


def _fewest_removals(s):
    unmatched_close = 0
    open_count = 0
    for c in s:
        if c == "(":
            open_count += 1
        elif c == ")":
            if open_count:
                open_count -= 1
            else:
                unmatched_close += 1
    return unmatched_close + open_count


def check(args, expected, actual):
    s = args["s"]
    if not isinstance(actual, str):
        return False
    rest = iter(s)
    if not all(c in rest for c in actual):  # only brackets may be removed, and the rest keep their order
        return False
    if sum(c.isalpha() for c in actual) != sum(c.isalpha() for c in s):
        return False
    return _valid(actual) and len(s) - len(actual) == _fewest_removals(s)
