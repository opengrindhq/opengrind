def calculate(s: str) -> int:
    # Wrong on purpose: a group's sign is not saved, so a group after a minus is added.
    total = 0
    number = 0
    sign = 1
    saved = []
    for c in s:
        if c.isdigit():
            number = number * 10 + int(c)
        elif c == "+" or c == "-":
            total += sign * number
            number = 0
            sign = 1 if c == "+" else -1
        elif c == "(":
            saved.append(total)
            total = 0
            sign = 1
        elif c == ")":
            group = total + sign * number
            number = 0
            before = saved.pop()
            total = before + group
            sign = 1
    return total + sign * number
