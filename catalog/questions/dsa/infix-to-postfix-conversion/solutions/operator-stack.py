def to_postfix(expression: str) -> str:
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
            # Release waiting operators that bind at least as tightly. A power sign never releases another power sign.
            while ops and ops[-1] != "(" and (
                rank[ops[-1]] > rank[ch] or (rank[ops[-1]] == rank[ch] and ch != "^")
            ):
                out.append(ops.pop())
            ops.append(ch)
        else:
            out.append(ch)
    while ops:
        out.append(ops.pop())
    return "".join(out)
