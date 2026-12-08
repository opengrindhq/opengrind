def is_number(s):
    seen_digit = False  # a digit has been read in the current part (the number or the exponent)
    seen_dot = False
    seen_exp = False
    for i, ch in enumerate(s):
        if "0" <= ch <= "9":
            seen_digit = True
        elif ch in "+-":
            # A sign is only allowed first, or straight after the exponent letter.
            if i != 0 and s[i - 1] not in "eE":
                return False
        elif ch in "eE":
            # The exponent needs a number in front of it, and there can be only one.
            if seen_exp or not seen_digit:
                return False
            seen_exp = True
            seen_digit = False  # the exponent itself needs digits
        elif ch == ".":
            # One dot, and never inside the exponent.
            if seen_dot or seen_exp:
                return False
            seen_dot = True
        else:
            return False
    return seen_digit
