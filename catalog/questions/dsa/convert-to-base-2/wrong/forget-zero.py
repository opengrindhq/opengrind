def base_neg2(n: int) -> str:
    # Wrong on purpose: the loop never runs for 0, so the answer comes back as an empty string.
    digits = []
    while n != 0:
        bit = n & 1
        digits.append(str(bit))
        n = (n - bit) // -2
    return "".join(reversed(digits))
