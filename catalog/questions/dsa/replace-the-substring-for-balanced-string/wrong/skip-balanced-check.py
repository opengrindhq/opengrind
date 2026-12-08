def balanced_string(s: str) -> int:
    # Wrong on purpose: the window search never checks whether the string is already balanced.
    n = len(s)
    target = n // 4
    surplus = {c: s.count(c) - target for c in "QWER" if s.count(c) > target}
    inside = {c: 0 for c in surplus}
    best = n
    left = 0
    for right, ch in enumerate(s):
        if ch in inside:
            inside[ch] += 1
        while left <= right and all(inside[c] >= surplus[c] for c in surplus):
            best = min(best, right - left + 1)
            if s[left] in inside:
                inside[s[left]] -= 1
            left += 1
    return best
