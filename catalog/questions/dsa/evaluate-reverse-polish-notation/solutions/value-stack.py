def eval_r_p_n(tokens):
    values = []  # operands waiting for an operator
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
                # Truncate toward zero. Python's // rounds down, which is wrong for negative results.
                q = abs(a) // abs(b)
                values.append(q if (a < 0) == (b < 0) else -q)
        else:
            values.append(int(t))
    return values[-1]
