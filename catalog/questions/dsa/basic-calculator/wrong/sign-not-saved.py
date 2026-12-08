def calculate(s: str) -> int:
    # Wrong on purpose: a group's sign is not saved, so a group after a minus is added.
    result = 0
    number = 0
    sign = 1
    saved = []
    for c in s:
        if c.isdigit():
            number = number * 10 + int(c)
        elif c == "+" or c == "-":
            result += sign * number
            number = 0
            sign = 1 if c == "+" else -1
        elif c == "(":
            saved.append(result)
            result = 0
            sign = 1
        elif c == ")":
            result += sign * number
            number = 0
            result = saved.pop() + result
            sign = 1
    return result + sign * number
