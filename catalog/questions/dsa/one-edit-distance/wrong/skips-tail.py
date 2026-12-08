def one_edit_distance(s: str, t: str) -> bool:
    # Wrong on purpose: once a mismatch is found, accepts the strings without comparing what follows it.
    n, m = len(s), len(t)
    if abs(n - m) > 1:
        return False
    i = 0
    while i < min(n, m) and s[i] == t[i]:
        i += 1
    return i < max(n, m)
