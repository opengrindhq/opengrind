def postfix_to_prefix(expr: str) -> str:
    # Wrong on purpose: the piece on top is the right operand, but it is written first.
    pieces = []
    for ch in expr:
        if ch.isalpha():
            pieces.append(ch)
        else:
            right = pieces.pop()
            left = pieces.pop()
            pieces.append(ch + right + left)
    return pieces[-1]
