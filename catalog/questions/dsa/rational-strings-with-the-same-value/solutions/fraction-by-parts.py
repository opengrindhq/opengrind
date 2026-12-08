from math import gcd


def is_rational_equal(s: str, t: str) -> bool:
    return to_fraction(s) == to_fraction(t)


def to_fraction(text: str) -> tuple[int, int]:
    repeating = ""
    if "(" in text:
        text, rest = text.split("(")
        repeating = rest[:-1]
    whole, _, digits = text.partition(".")
    a, b = len(digits), len(repeating)
    # The integer part and the non-repeating digits, read as one number over 10^a.
    head = int(whole + digits)
    if b == 0:
        num, den = head, 10**a
    else:
        nines = 10**b - 1
        den = 10**a * nines
        num = head * nines + int(repeating)
    g = gcd(num, den)
    return num // g, den // g
