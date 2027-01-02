def digit_complement(n: int) -> int:
    rest = n
    total = 0
    place = 1
    while rest > 0:
        digit = rest % 10
        mapped = 9 - digit
        added = mapped * place
        total += added
        place *= 10
        rest //= 10
    return total
