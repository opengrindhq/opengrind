def missing_digit(equation: str) -> int:
    # Wrong on purpose: only tries digits 1 to 9, so a missing 0 is never found.
    a, b_text, c = equation.replace("=", " ").replace("/", " ").split()
    for digit in range(1, 10):
        b_filled = b_text.replace("x", str(digit))
        if b_filled[0] == "0":
            continue
        if int(a) == int(b_filled) * int(c):
            return digit
    return -1
