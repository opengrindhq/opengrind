def eval_r_p_n(tokens):
    values = []  # finished values still waiting for an operator, the newest last
    for token in tokens:
        if token in ("+", "-", "*", "/"):
            right = values.pop()  # finished last, so it is on top
            left = values.pop()
            if token == "+":
                result = left + right
            elif token == "-":
                result = left - right
            elif token == "*":
                result = left * right
            else:
                # Truncate toward zero. Python's // rounds down, which is wrong for negative results.
                result = abs(left) // abs(right)
                if (left < 0) != (right < 0):
                    result = -result
            values.append(result)
        else:
            values.append(int(token))
    return values[-1]
