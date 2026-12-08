def balanced_string(s: str) -> int:
    n = len(s)
    target = n // 4
    # How many extra copies of each over-used letter the overwritten stretch has to hold.
    surplus = {c: s.count(c) - target for c in "QWER" if s.count(c) > target}
    if not surplus:
        return 0
    inside = {c: 0 for c in surplus}
    best = n
    left = 0
    for right, ch in enumerate(s):
        if ch in inside:
            inside[ch] += 1
        while all(inside[c] >= surplus[c] for c in surplus):
            best = min(best, right - left + 1)
            if s[left] in inside:
                inside[s[left]] -= 1
            left += 1
    return best
