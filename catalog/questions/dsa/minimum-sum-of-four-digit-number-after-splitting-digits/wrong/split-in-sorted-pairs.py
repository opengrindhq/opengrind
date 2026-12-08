def minimum_sum(num: int) -> int:
    # Wrong on purpose: pairs the ordered digits as they come, two at a time.
    digits = sorted(str(num))
    return int("".join(digits[:2])) + int("".join(digits[2:]))
