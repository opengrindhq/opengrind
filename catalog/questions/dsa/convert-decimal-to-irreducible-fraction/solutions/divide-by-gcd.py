from math import gcd


def convert_decimal(integer_part: str, fractional_part: str) -> list[int]:
    num = int(integer_part) * 100000000 + int(fractional_part)
    den = 100000000
    g = gcd(num, den)
    return [num // g, den // g]
