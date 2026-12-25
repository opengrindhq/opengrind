from math import gcd


def convert_decimal(integer_part: str, fractional_part: str) -> list[int]:
    top = int(integer_part) * 100000000 + int(fractional_part)
    bottom = 100000000
    factor = gcd(top, bottom)
    return [top // factor, bottom // factor]
