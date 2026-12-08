def remove_invalid_parentheses(s: str) -> list[str]:
    # Wrong on purpose: one pass drops the extra ')', one pass drops the extra '(', and only that single string is returned.
    out = []
    balance = 0
    for c in s:
        if c == "(":
            balance += 1
        elif c == ")":
            if balance == 0:
                continue
            balance -= 1
        out.append(c)
    res = []
    for c in reversed(out):
        if c == "(" and balance > 0:
            balance -= 1
            continue
        res.append(c)
    return ["".join(reversed(res))]
