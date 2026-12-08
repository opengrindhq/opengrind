def calculate(s: str) -> int:
    result = 0  # total of the current group, not counting the number being read
    number = 0  # the number being read
    sign = 1  # sign for the next number in this group
    saved = []  # (total, sign) of each group that is still open
    for c in s:
        if c.isdigit():
            number = number * 10 + int(c)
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
