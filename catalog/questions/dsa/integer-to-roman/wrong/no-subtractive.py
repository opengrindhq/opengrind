def int_to_roman(num):
    # Wrong on purpose: no subtractive pairs, so 4 becomes IIII and 9 becomes VIIII.
    table = [(1000, "M"), (500, "D"), (100, "C"), (50, "L"), (10, "X"), (5, "V"), (1, "I")]
    out = []
    for value, symbol in table:
        while num >= value:
            out.append(symbol)
            num -= value
    return "".join(out)
