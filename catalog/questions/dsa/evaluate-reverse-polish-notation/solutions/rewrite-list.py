def eval_r_p_n(tokens):
    rest = list(tokens)
    while len(rest) > 1:
        at = 0  # the first operator in what is left
        while rest[at] not in ("+", "-", "*", "/"):
            at += 1
        operator = rest[at]
        left, right = int(rest[at - 2]), int(rest[at - 1])
        if operator == "+":
            result = left + right
        elif operator == "-":
            result = left - right
        elif operator == "*":
            result = left * right
        else:
            # Truncate toward zero. Python's // rounds down, which is wrong for negative results.
            result = abs(left) // abs(right)
            if (left < 0) != (right < 0):
                result = -result
        rest[at - 2:at + 1] = [str(result)]  # one value takes the place of three tokens
    return int(rest[0])
