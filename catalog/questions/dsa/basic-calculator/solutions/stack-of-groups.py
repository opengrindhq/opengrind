def calculate(s: str) -> int:
    total = 0  # total of the current group, not counting the number being read
    number = 0  # the number being read
    sign = 1  # sign in front of the number or group that comes next
    saved = []  # (total, sign) in front of each group that is still open
    for c in s:
        if c.isdigit():
            number = number * 10 + int(c)
        elif c == "+" or c == "-":
            total += sign * number
            number = 0
            sign = 1 if c == "+" else -1
        elif c == "(":
            saved.append((total, sign))
            total, sign = 0, 1
        elif c == ")":
            group = total + sign * number
            number = 0
            before, front = saved.pop()
            total = before + front * group
    return total + sign * number
