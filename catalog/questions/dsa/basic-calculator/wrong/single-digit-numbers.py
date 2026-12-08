def calculate(s: str) -> int:
    # Wrong on purpose: each digit is taken as a number on its own, so 100 is read as 0.
    result = 0
    number = 0
    sign = 1
    saved = []
    for c in s:
        if c.isdigit():
            number = int(c)
        elif c == "+" or c == "-":
            result += sign * number
            number = 0
            sign = 1 if c == "+" else -1
        elif c == "(":
            saved.append((result, sign))
            result, sign = 0, 1
        elif c == ")":
            result += sign * number
            number = 0
            outer_result, outer_sign = saved.pop()
            result = outer_result + outer_sign * result
    return result + sign * number
