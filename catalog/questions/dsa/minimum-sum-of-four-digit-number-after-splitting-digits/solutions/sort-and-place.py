def add(a: str, b: str) -> int:
    return int(a) + int(b)


def minimum_sum(num: int) -> int:
    digits = sorted(str(num))
    # The two smallest digits take the tens places and the two largest take the units places.
    tens = add(digits[0], digits[1])
    units = add(digits[2], digits[3])
    total = tens * 10 + units
    return total
