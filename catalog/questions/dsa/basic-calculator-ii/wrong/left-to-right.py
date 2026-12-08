def calculate(s):
    # Wrong on purpose: every operator is applied strictly from left to right, so times and divide get no priority.
    value = 0
    number = 0
    op = "+"
    for ch in s + "+":
        if ch == " ":
            continue
        if ch.isdigit():
            number = number * 10 + int(ch)
            continue
        if op == "+":
            value += number
        elif op == "-":
            value -= number
        elif op == "*":
            value *= number
        else:
            quotient = abs(value) // number
            value = quotient if value >= 0 else -quotient
        op, number = ch, 0
    return value
