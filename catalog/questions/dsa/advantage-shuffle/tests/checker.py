def advantage(values, opponents):
    return sum(1 for v, o in zip(values, opponents) if v > o)


def check(args, expected, actual):
    # Many rearrangements tie for the best advantage. Accept any rearrangement of nums1 that wins as many
    # positions as the reference answer does.
    if sorted(actual) != sorted(args["nums1"]):
        return False
    return advantage(actual, args["nums2"]) == advantage(expected, args["nums2"])
