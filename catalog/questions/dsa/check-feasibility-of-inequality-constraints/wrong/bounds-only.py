def check_constraints(constraints: list[str]) -> bool:
    # Wrong on purpose: only the constant comparisons, one letter at a time, ignoring strictness.
    low = [-10**9] * 26
    high = [10**9] * 26
    for text in constraints:
        left, op, right = text.split()
        if right[0].isalpha():
            continue
        x = ord(left) - 97
        c = int(right)
        if op in ('<', '<='):
            high[x] = min(high[x], c)
        else:
            low[x] = max(low[x], c)
    return all(low[i] <= high[i] for i in range(26))
