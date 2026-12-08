import math


def count_digits(x: str) -> int:
    # Wrong on purpose: float log10 rounds numbers just below a power of ten up to that power.
    return int(math.log10(int(x))) + 1
