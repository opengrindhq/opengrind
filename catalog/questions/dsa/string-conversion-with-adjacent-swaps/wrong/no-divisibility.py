def can_convert(a: str, b: str, k: int) -> bool:
    # Wrong on purpose: the surplus is raised without checking that it splits into whole bunches of k.
    count_a = [0] * 26
    count_b = [0] * 26
    for ch in a:
        count_a[ord(ch) - ord('a')] += 1
    for ch in b:
        count_b[ord(ch) - ord('a')] += 1
    raised = 0
    for c in range(26):
        need = count_b[c]
        have = count_a[c] + raised
        if have < need:
            return False
        surplus = have - need
        if c == 25:
            return surplus == 0
        raised = surplus
    return True
