def check(args, expected, actual):
    # Many strings are right, so accept any length-n binary string that isn't in the list.
    nums = args["nums"]
    n = len(nums)
    if not isinstance(actual, str) or len(actual) != n:
        return False
    if any(c not in "01" for c in actual):
        return False
    return actual not in set(nums)
