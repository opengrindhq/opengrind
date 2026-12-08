from math import isqrt


def has_pronic_substring(s: str) -> bool:
    # Wrong on purpose: a window with value 0 is counted as a match.
    n = len(s)
    for start in range(n):
        value = 0
        for end in range(start, min(n, start + 9)):
            value = value * 10 + int(s[end])
            if value == 0:
                return True
            root = isqrt(4 * value + 1)
            if root * root == 4 * value + 1:
                return True
    return False
