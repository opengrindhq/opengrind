def one_edit_distance(s: str, t: str) -> bool:
    n, m = len(s), len(t)
    if abs(n - m) > 1:
        return False
    if n == m:
        # Try each position as the one replacement, and compare the rest one character at a time.
        for k in range(n):
            if all(s[x] == t[x] for x in range(n) if x != k) and s[k] != t[k]:
                return True
        return False
    # Otherwise the longer string loses one character: try dropping each position.
    short, long_ = (s, t) if n < m else (t, s)
    for k in range(len(long_)):
        if all((long_[x] if x < k else long_[x + 1]) == short[x] for x in range(len(short))):
            return True
    return False
