from math import gcd


def convert_decimal(integer_part: str, fractional_part: str) -> list[int]:
    # Wrong on purpose: the integer part is dropped, so only the digits after the point are used.
    num = int(fractional_part)
    den = 100000000
    g = gcd(num, den)
    return [num // g, den // g]
