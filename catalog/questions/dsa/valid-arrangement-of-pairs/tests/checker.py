"""Many arrangements are valid, so answers are checked rather than compared. The arrangement must use every pair
exactly once, and each pair must start where the pair before it ended."""


def check(args, expected, actual):
    pairs = args["pairs"]
    if type(actual) is not list or len(actual) != len(pairs):
        return False
    if any(type(p) is not list or len(p) != 2 for p in actual):
        return False
    if sorted(tuple(p) for p in actual) != sorted(tuple(p) for p in pairs):
        return False
    return all(actual[i][1] == actual[i + 1][0] for i in range(len(actual) - 1))
