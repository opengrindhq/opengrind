from math import isqrt


def has_pronic_substring(s: str) -> bool:
    # Wrong on purpose: the window may grow to ten digits, one more than the rule allows.
    n = len(s)
    for start in range(n):
        value = 0
        for end in range(start, min(n, start + 10)):
            digit = int(s[end])
            value = value * 10 + digit
            if value == 0:
                continue
            m = 4 * value + 1
            root = isqrt(m)
            square = root * root
            if square == m:
                return True
    return False
