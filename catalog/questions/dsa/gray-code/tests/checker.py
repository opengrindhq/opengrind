"""Accepts any list that meets the rules: 2^n distinct values in range, starting at 0, with every
neighbour (the last and the first included) differing in exactly one bit."""


def check(args, expected, actual):
    n = args["n"]
    size = 1 << n
    if not isinstance(actual, list) or len(actual) != size:
        return False
    if actual[0] != 0 or len(set(actual)) != size:
        return False
    if any(not isinstance(x, int) or x < 0 or x >= size for x in actual):
        return False

    def one_bit_apart(a, b):
        return bin(a ^ b).count("1") == 1

    if not all(one_bit_apart(actual[i], actual[i + 1]) for i in range(size - 1)):
        return False
    return one_bit_apart(actual[-1], actual[0])
