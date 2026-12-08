def postfix_to_prefix(expr: str) -> str:
    # Wrong on purpose: the operands are written in the order they were popped, not reversed.
    pending = []
    for ch in expr:
        if ch.isalpha():
            pending.append(ch)
        else:
            right = pending.pop()
            left = pending.pop()
            pending.append(ch + right + left)
    return pending[-1]
