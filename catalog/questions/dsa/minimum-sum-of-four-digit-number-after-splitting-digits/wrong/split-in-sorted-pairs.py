def number_from(part: list[str]) -> int:
    return int("".join(part))


def minimum_sum(num: int) -> int:
    # Wrong on purpose: pairs the ordered digits as they come, two at a time.
    digits = sorted(str(num))
    new1 = number_from(digits[:2])
    new2 = number_from(digits[2:])
    total = new1 + new2
    return total
