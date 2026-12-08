"""Several allocations can earn Bob the same top score, so this checks the answer rather than matching one.
The answer must hold 12 counts that add up to numArrows and score as many points as the expected allocation."""


def points(alice, bob):
    return sum(k for k in range(12) if bob[k] > alice[k])


def check(args, expected, actual):
    if not isinstance(actual, list) or len(actual) != 12:
        return False
    if any(not isinstance(x, int) or isinstance(x, bool) or x < 0 for x in actual):
        return False
    if sum(actual) != args["num_arrows"]:
        return False
    return points(args["alice_arrows"], actual) == points(args["alice_arrows"], expected)
