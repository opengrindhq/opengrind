def redundant_brackets(s: str) -> bool:
    # Wrong on purpose: remembers an operator from anywhere earlier and never resets it for each pair.
    seen_op = False
    for c in s:
        if c in '+-*/':
            seen_op = True
        elif c == ')' and not seen_op:
            return True
    return False
