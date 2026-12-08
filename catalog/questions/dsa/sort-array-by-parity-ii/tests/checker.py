def check(args, expected, actual):
    # Many arrangements are valid, so check the rule rather than one exact answer:
    # the same values as the input, and each value's parity matches its index's parity.
    nums = args["nums"]
    if not isinstance(actual, list) or sorted(actual) != sorted(nums):
        return False
    return all(value % 2 == index % 2 for index, value in enumerate(actual))
