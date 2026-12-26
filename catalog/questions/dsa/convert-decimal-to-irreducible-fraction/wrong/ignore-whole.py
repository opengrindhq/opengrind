from math import gcd


def convert_decimal(integer_part: str, fractional_part: str) -> list[int]:
    # Wrong on purpose: the integer part is dropped, so the top holds only the fractional part.
    top = int(fractional_part)
    bottom = 100000000
    factor = gcd(top, bottom)
    return [top // factor, bottom // factor]
