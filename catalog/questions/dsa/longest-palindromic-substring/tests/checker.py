"""Several pieces can tie for the longest palindrome, so this checks the answer rather than matching one.
It must be a palindrome that appears in s, and as long as the expected answer."""


def check(args, expected, actual):
    s = args["s"]
    if not isinstance(actual, str):
        return False
    if actual not in s or actual != actual[::-1]:
        return False
    return len(actual) == len(expected)
