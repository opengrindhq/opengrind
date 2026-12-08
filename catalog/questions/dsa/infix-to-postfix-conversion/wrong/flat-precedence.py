def to_postfix(expression: str) -> str:
    # Wrong on purpose: every operator releases every waiting operator, so precedence is ignored.
    out = []
    ops = []
    for ch in expression:
        if ch == "(":
            ops.append(ch)
        elif ch == ")":
            while ops[-1] != "(":
                out.append(ops.pop())
            ops.pop()
        elif ch in "+-*/^":
            while ops and ops[-1] != "(":
                out.append(ops.pop())
            ops.append(ch)
        else:
            out.append(ch)
    while ops:
        out.append(ops.pop())
    return "".join(out)
