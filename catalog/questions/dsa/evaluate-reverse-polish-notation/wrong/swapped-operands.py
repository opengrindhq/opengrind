def eval_r_p_n(tokens):
    # Wrong on purpose: takes the operands in the wrong order, so the left one becomes the right one.
    values = []
    for t in tokens:
        if t in ("+", "-", "*", "/"):
            first = values.pop()
            second = values.pop()
            if t == "+":
                values.append(first + second)
            elif t == "-":
                values.append(first - second)
            elif t == "*":
                values.append(first * second)
            else:
                values.append(int(first / second))
        else:
            values.append(int(t))
    return values[-1]
