def add_operators(num: str, target: int) -> list[str]:
    found: list[str] = []

    def extend(start: int, expr: str, value: int, last: int) -> None:
        # value: the total so far; last: the last term, which a '*' replaces with its product.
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
                extend(end, digits, operand, operand)
            else:
                extend(end, f"{expr}+{digits}", value + operand, operand)
                extend(end, f"{expr}-{digits}", value - operand, -operand)
                extend(end, f"{expr}*{digits}", value - last + last * operand, last * operand)

    extend(0, "", 0, 0)
    return found
