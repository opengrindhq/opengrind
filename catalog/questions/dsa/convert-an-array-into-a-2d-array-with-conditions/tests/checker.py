from collections import Counter


def check(args, expected, actual):
    nums = args["nums"]
    if not isinstance(actual, list) or not all(isinstance(row, list) for row in actual):
        return False
    if any(not row or len(set(row)) != len(row) for row in actual):
        return False
    counts = Counter(nums)
    if Counter(x for row in actual for x in row) != counts:
        return False
    return len(actual) == max(counts.values())
