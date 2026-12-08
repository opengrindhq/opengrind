def min_window(s: str, t: str) -> str:
    # Wrong on purpose: when the window is complete, only one spare letter is dropped from the left.
    need = {}
    for ch in t:
        need[ch] = need.get(ch, 0) + 1
    missing = len(t)
    best = None
    left = 0
    for right, ch in enumerate(s):
        if need.get(ch, 0) > 0:
            missing -= 1
        need[ch] = need.get(ch, 0) - 1
        if missing == 0:
            if need[s[left]] < 0:
                need[s[left]] += 1
                left += 1
            candidate = s[left:right + 1]
            if best is None or len(candidate) < len(best):
                best = candidate
            need[s[left]] += 1
            if need[s[left]] > 0:
                missing += 1
            left += 1
    return "" if best is None else best
