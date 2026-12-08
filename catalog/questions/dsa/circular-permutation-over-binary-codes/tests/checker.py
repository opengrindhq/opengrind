def check(args, expected, actual):
    """Accepts any list that follows the rules: every number from 0 to 2^n - 1 once, starting at start,
    with one bit changed between neighbours and between the last number and the first."""
    n, start = args["n"], args["start"]
    size = 1 << n
    if not isinstance(actual, list) or len(actual) != size:
        return False
    if actual[0] != start or sorted(actual) != list(range(size)):
        return False

    def one_bit(a, b):
        x = a ^ b
        return x != 0 and x & (x - 1) == 0

    return all(one_bit(actual[i], actual[i + 1]) for i in range(size - 1)) and one_bit(actual[0], actual[-1])
