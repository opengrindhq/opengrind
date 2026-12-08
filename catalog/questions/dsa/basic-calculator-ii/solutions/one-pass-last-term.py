def calculate(s):
    total = 0    # the sum of the terms that are finished
    term = 0     # the open term, still able to take a times or divide
    number = 0   # the number being read
    op = "+"     # the operator in front of that number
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
            # Integer division that rounds toward zero, for either sign.
            quotient = abs(term) // number
            term = quotient if term >= 0 else -quotient
        op, number = ch, 0
    return total + term
