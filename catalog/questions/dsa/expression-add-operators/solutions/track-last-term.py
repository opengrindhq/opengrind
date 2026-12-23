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
                plus = value + operand
                minus = value - operand
                rest = value - last  # the total without its last term
                product = last * operand
                times = rest + product
                extend(end, f"{expr}+{digits}", plus, operand)
                extend(end, f"{expr}-{digits}", minus, -operand)
                extend(end, f"{expr}*{digits}", times, product)

    extend(0, "", 0, 0)
    return found
