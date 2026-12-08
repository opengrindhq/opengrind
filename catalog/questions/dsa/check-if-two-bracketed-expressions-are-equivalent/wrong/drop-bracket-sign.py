def _counts(expr: str) -> dict:
    totals = {}
    groups = [1]
    pending = 1
    for ch in expr:
        if ch == '+':
            continue
        if ch == '-':
            pending = -pending
        elif ch == '(':
            # Wrong on purpose: the minus sign in front of the bracket is dropped.
            groups.append(groups[-1])
            pending = 1
        elif ch == ')':
            groups.pop()
            pending = 1
        else:
            totals[ch] = totals.get(ch, 0) + groups[-1] * pending
            pending = 1
    return {k: v for k, v in totals.items() if v != 0}


def check_equivalent(s1: str, s2: str) -> bool:
    return _counts(s1) == _counts(s2)
