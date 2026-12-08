def add_operators(num: str, target: int) -> list[str]:
    found: list[str] = []

    def extend(start: int, expr: str, value: int) -> None:
        if start == len(num):
            if value == target:
                found.append(expr)
            return
        for end in range(start + 1, len(num) + 1):
            digits = num[start:end]
            if len(digits) > 1 and digits[0] == "0":
                break
            operand = int(digits)
            if start == 0:
                extend(end, digits, operand)
            else:
                extend(end, f"{expr}+{digits}", value + operand)
                extend(end, f"{expr}-{digits}", value - operand)
                extend(end, f"{expr}*{digits}", value * operand)

    extend(0, "", 0)
    return found
