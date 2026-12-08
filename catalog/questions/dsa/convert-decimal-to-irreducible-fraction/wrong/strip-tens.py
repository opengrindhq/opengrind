def convert_decimal(integer_part: str, fractional_part: str) -> list[int]:
    # Wrong on purpose: cancels only shared factors of ten, so a shared 5 or 2 is left in place.
    num = int(integer_part) * 100000000 + int(fractional_part)
    den = 100000000
    while num % 10 == 0 and den % 10 == 0:
        num //= 10
        den //= 10
    return [num, den]
