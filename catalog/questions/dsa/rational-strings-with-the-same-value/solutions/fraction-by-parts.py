from math import gcd


def is_rational_equal(s: str, t: str) -> bool:
    return to_fraction(s) == to_fraction(t)


def to_fraction(text: str) -> tuple[int, int]:
    plain, repeating = text, ""
    if "(" in text:
        plain, rest = text.split("(")
        repeating = rest[:-1]
    whole, _, digits = plain.partition(".")
    a, b = len(digits), len(repeating)
    # shift copies of the number have the dot right before the block, and head before the dot.
    shift = 10**a
    head = int(whole + digits)
    if b == 0:
        num, den = head, shift
    else:
        # The block alone is worth block / nines, with one nine for each of its digits.
        block = int(repeating)
        nines = 10**b - 1
        den = shift * nines
        num = head * nines + block
    g = gcd(num, den)
    low_den = den // g
    low_num = num // g
    return low_num, low_den
