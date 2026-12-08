def calculate(s):
    # Wrong on purpose: a quotient keeps its fraction through the rest of the expression, and only the answer is cut down.
    total = 0.0
    term = 0.0
    number = 0
    op = "+"
    for ch in s + "+":
        if ch == " ":
            continue
        if ch.isdigit():
            number = number * 10 + int(ch)
            continue
        if op == "+":
            total += term
            term = number
        elif op == "-":
            total += term
            term = -number
        elif op == "*":
            term *= number
        else:
            term = term / number
        op, number = ch, 0
    return int(total + term)
