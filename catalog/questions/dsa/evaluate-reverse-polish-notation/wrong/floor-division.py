def eval_r_p_n(tokens):
    # Wrong on purpose: // rounds toward negative infinity, not toward zero.
    values = []
    for t in tokens:
        if t in ("+", "-", "*", "/"):
            b = values.pop()
            a = values.pop()
            if t == "+":
                values.append(a + b)
            elif t == "-":
                values.append(a - b)
            elif t == "*":
                values.append(a * b)
            else:
                values.append(a // b)
        else:
            values.append(int(t))
    return values[-1]
