def convert_decimal(integer_part: str, fractional_part: str) -> list[int]:
    # Wrong on purpose: divides only by ten, so a shared 5 or 2 is left in place.
    top = int(integer_part) * 100000000 + int(fractional_part)
    bottom = 100000000
    while top % 10 == 0 and bottom % 10 == 0:
        top //= 10
        bottom //= 10
    return [top, bottom]
