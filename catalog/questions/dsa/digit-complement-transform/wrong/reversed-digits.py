def digit_complement(n: int) -> int:
    # Wrong on purpose: builds the answer from the last digit first, so the digits come out reversed.
    rest = n
    total = 0
    while rest > 0:
        digit = rest % 10
        mapped = 9 - digit
        total = total * 10 + mapped
        rest //= 10
    return total
