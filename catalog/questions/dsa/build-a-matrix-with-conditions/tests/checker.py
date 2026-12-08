"""Many grids can meet the rules, so the answer is checked against the rules rather than compared to expected.
An empty expected answer means no grid exists, and the candidate must return an empty list. Otherwise the candidate
must return a k by k grid that holds each of 1..k exactly once, with zeros elsewhere, and meets every rule."""


def check(args, expected, actual):
    k = args["k"]
    if not expected:
        return actual == []
    if not isinstance(actual, list) or len(actual) != k:
        return False
    spot = {}
    for r, row in enumerate(actual):
        if not isinstance(row, list) or len(row) != k:
            return False
        for c, v in enumerate(row):
            if v == 0:
                continue
            if type(v) is not int or not 1 <= v <= k or v in spot:
                return False
            spot[v] = (r, c)
    if len(spot) != k:
        return False
    for above, below in args["row_conditions"]:
        if spot[above][0] >= spot[below][0]:
            return False
    for left, right in args["col_conditions"]:
        if spot[left][1] >= spot[right][1]:
            return False
    return True
