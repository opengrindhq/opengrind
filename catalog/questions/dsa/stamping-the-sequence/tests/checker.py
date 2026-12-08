"""Accepts any order of presses that makes the target, within the press limit and inside the row."""


def check(args, expected, actual):
    stamp, target = args["stamp"], args["target"]
    if not actual:
        return not expected
    m, n = len(stamp), len(target)
    if len(actual) > 10 * n:
        return False
    row = ["?"] * n
    for start in actual:
        if not (isinstance(start, int) and 0 <= start <= n - m):
            return False
        row[start:start + m] = list(stamp)
    return "".join(row) == target
