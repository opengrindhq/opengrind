"""Many arrangements are right, so this checks the answer rather than matching one. An empty answer is right only
when the expected answer is empty too. Otherwise the answer must use exactly the letters of s, in any order, with
no two equal letters side by side."""
from collections import Counter


def check(args, expected, actual):
    s = args["s"]
    if not isinstance(actual, str):
        return False
    if expected == "":
        return actual == ""
    if actual == "" or Counter(actual) != Counter(s):
        return False
    return all(a != b for a, b in zip(actual, actual[1:]))
