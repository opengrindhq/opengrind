def min_operations_to_flip(expression: str) -> int:
    # Each finished part is (value, cost to make it 0, cost to make it 1).
    parts = []
    ops = []
    for ch in expression:
        if ch == "(":
            ops.append(ch)
        elif ch in "01":
            parts.append((0, 0, 1) if ch == "0" else (1, 1, 0))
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
    right = parts.pop()
    left = parts.pop()
    op = ops.pop()
    lv, l0, l1 = left
    rv, r0, r1 = right
    if op == "&":
        value = lv & rv
        # Keeping & needs one 0 or two 1s; changing it to | needs two 0s or one 1.
        cost0 = min(l0, r0, l0 + r0 + 1)
        cost1 = min(l1 + r1, min(l1, r1) + 1)
    else:
        value = lv | rv
        cost0 = min(l0 + r0, min(l0, r0) + 1)
        cost1 = min(l1, r1, l1 + r1 + 1)
    parts.append((value, cost0, cost1))
