"""Many pieces can be the longest repeated one, so the answer is not compared exactly. The actual answer must be a
piece of s that occurs at least twice, where the two occurrences may overlap, and it must have the same length as
the expected answer, which is the true longest length. The empty string is right exactly when nothing repeats."""


def check(args, expected, actual):
    s = args["s"]
    if type(actual) is not str or len(actual) != len(expected):
        return False
    if not actual:
        return True
    first = s.find(actual)
    return first != -1 and s.find(actual, first + 1) != -1
