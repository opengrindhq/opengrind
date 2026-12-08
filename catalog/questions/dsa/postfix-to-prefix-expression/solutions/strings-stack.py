def postfix_to_prefix(expr: str) -> str:
    pieces = []
    for ch in expr:
        if ch.isalpha():
            pieces.append(ch)
        else:
            right = pieces.pop()
            left = pieces.pop()
            pieces.append(ch + left + right)
    return pieces[-1]
