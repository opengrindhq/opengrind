def one_edit_distance(s: str, t: str) -> bool:
    n, m = len(s), len(t)
    if abs(n - m) > 1:
        return False
    if n > m:
        s, t, n, m = t, s, m, n
    if n == m:
        # Try each position k as the one replacement: every other position must match.
        for k in range(n):
            x = 0
            while x < n and (x == k or s[x] == t[x]):
                x += 1
            if x == n and s[k] != t[k]:
                return True
        return False
    # t has one extra character: try dropping each one, and compare what is kept with s.
    for k in range(m):
        x = 0
        while x < n:
            kept = t[x] if x < k else t[x + 1]
            if kept != s[x]:
                break
            x += 1
        if x == n:
            return True
    return False
