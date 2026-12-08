"""Accepts any valid answer. The lost rolls must be n values from 1 to 6 that total the needed amount,
or the answer must be empty when no such values exist."""


def check(args, expected, actual):
    rolls, mean, n = args["rolls"], args["mean"], args["n"]
    needed = mean * (len(rolls) + n) - sum(rolls)
    if needed < n or needed > 6 * n:
        return actual == []
    if not isinstance(actual, list) or len(actual) != n:
        return False
    return all(1 <= value <= 6 for value in actual) and sum(actual) == needed
