def min_operations_to_flip(expression: str) -> int:
    # Wrong on purpose: an | that should give 0 is priced as needing both sides at 0, never as changing it to &.
    parts = []
    ops = []
    for ch in expression:
        if ch == "(":
            ops.append(ch)
        elif ch in "01":
            digit = int(ch)
            parts.append((digit, digit, 1 - digit))
        elif ch in "&|":
            while ops and ops[-1] in "&|":
                _combine(parts, ops)
            ops.append(ch)
        else:
            while ops[-1] != "(":
                _combine(parts, ops)
            ops.pop()
    while ops:
        _combine(parts, ops)
    value, cost0, cost1 = parts[0]
    return cost0 if value == 1 else cost1


def _combine(parts, ops):
    rv, r0, r1 = parts.pop()
    lv, l0, l1 = parts.pop()
    op = ops.pop()
    value = lv & rv if op == "&" else lv | rv
    and_change = 0 if op == "&" else 1
    or_change = 1 - and_change
    and0 = min(l0, r0) + and_change
    and1 = l1 + r1 + and_change
    or0 = l0 + r0 + or_change
    or1 = min(l1, r1) + or_change
    joined = (value, or0 if op == "|" else min(and0, or0), min(and1, or1))
    parts.append(joined)
