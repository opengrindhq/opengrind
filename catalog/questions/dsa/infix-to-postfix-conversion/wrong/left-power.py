def to_postfix(expression: str) -> str:
    # Wrong on purpose: the power sign groups from the left, like the other operators.
    rank = {"+": 1, "-": 1, "*": 2, "/": 2, "^": 3}
    out = []
    ops = []
    for ch in expression:
        if ch == "(":
            ops.append(ch)
        elif ch == ")":
            while ops[-1] != "(":
                out.append(ops.pop())
            ops.pop()
        elif ch in rank:
            while ops and ops[-1] != "(" and rank[ops[-1]] >= rank[ch]:
                out.append(ops.pop())
            ops.append(ch)
        else:
            out.append(ch)
    while ops:
        out.append(ops.pop())
    return "".join(out)
