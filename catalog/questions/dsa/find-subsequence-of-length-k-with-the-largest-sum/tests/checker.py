"""Many choices can tie for the largest total, so this checks the answer rather than matching one list.
The answer must have k numbers, must reach the expected total, and must be a subsequence of nums:
its numbers appear in nums in the same order."""


def check(args, expected, actual):
    if not isinstance(actual, list):
        return False
    if len(actual) != args["k"] or sum(actual) != sum(expected):
        return False
    it = iter(args["nums"])
    # "x in it" moves the iterator forward, so each match must come after the one before it.
    return all(x in it for x in actual)
