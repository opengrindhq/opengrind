def check(args, expected, actual):
    """Any order inside each group is right, as long as the list holds the same numbers and no odd number
    comes before an even one."""
    nums = args["nums"]
    if not isinstance(actual, list) or sorted(actual) != sorted(nums):
        return False
    seen_odd = False
    for x in actual:
        if x % 2 == 1:
            seen_odd = True
        elif seen_odd:
            return False
    return True
