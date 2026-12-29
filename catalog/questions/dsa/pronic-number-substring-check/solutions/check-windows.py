from math import isqrt


def has_pronic_substring(s: str) -> bool:
    n = len(s)
    for start in range(n):
        value = 0
        for end in range(start, min(n, start + 9)):
            digit = int(s[end])
            value = value * 10 + digit
            if value == 0:
                continue
            m = 4 * value + 1
            root = isqrt(m)
            square = root * root
            if square == m:  # a full square only when value is N * (N + 1)
                return True
    return False
