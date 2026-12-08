def calculate(s):
    terms = []
    number, op = 0, "+"
    for ch in s + "+":
        if ch == " ":
            continue
        if ch.isdigit():
            number = number * 10 + int(ch)
            continue
        if op == "+":
            terms.append(number)
        elif op == "-":
            terms.append(-number)
        elif op == "*":
            terms.append(terms.pop() * number)
        else:
            quotient = abs(terms[-1]) // number
            terms[-1] = quotient if terms[-1] >= 0 else -quotient
        op, number = ch, 0
    return sum(terms)
