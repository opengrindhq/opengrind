def min_flips(a: int, b: int, c: int) -> int:
    width = max(a.bit_length(), b.bit_length(), c.bit_length())
    # Zeros in front give all three texts the same length, so their columns line up.
    a_digits = format(a, "b").zfill(width)
    b_digits = format(b, "b").zfill(width)
    c_digits = format(c, "b").zfill(width)

    flips = 0
    for i in range(width):
        x = int(a_digits[i])
        y = int(b_digits[i])
        z = int(c_digits[i])
        ones = x + y
        if z == 0:
            cost = ones  # Both digits must end as 0, so every 1 is flipped.
        elif ones == 0:
            cost = 1  # A 1 is needed and neither digit is one.
        else:
            cost = 0  # A 1 is already there.
        flips += cost
    return flips
