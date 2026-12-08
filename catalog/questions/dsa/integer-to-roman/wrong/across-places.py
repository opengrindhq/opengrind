def int_to_roman(num):
    # Wrong on purpose: treats 49 as one less than 50 and writes IL, though a pair must stay within one place.
    table = [
        (1000, "M"), (999, "IM"), (900, "CM"), (500, "D"), (499, "ID"), (400, "CD"),
        (100, "C"), (99, "IC"), (90, "XC"), (50, "L"), (49, "IL"), (40, "XL"),
        (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I"),
    ]
    out = []
    for value, symbol in table:
        while num >= value:
            out.append(symbol)
            num -= value
    return "".join(out)
