# Several splits can be right, so a answer is judged by whether it is a valid chain for the string.
LIMIT = 2 ** 31


def check(args, expected, actual) -> bool:
    if not expected:
        # No split exists, so the only right answer is an empty list.
        return actual == []
    return valid(args["num"], actual)


def valid(num, seq) -> bool:
    if not isinstance(seq, list) or len(seq) < 3:
        return False
    if any(not isinstance(x, int) or isinstance(x, bool) or x < 0 or x >= LIMIT for x in seq):
        return False
    # Writing each number in its usual form must rebuild the string exactly, which rules out leading zeros.
    if "".join(str(x) for x in seq) != num:
        return False
    return all(seq[i] + seq[i + 1] == seq[i + 2] for i in range(len(seq) - 2))
