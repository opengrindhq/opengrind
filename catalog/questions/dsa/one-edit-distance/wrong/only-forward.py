def one_edit_distance(s: str, t: str) -> bool:
    # Wrong on purpose: only considers edits that grow s or keep its length, never a deletion from s.
    n, m = len(s), len(t)
    if m < n or m > n + 1:
        return False
    i = 0
    while i < n and s[i] == t[i]:
        i += 1
    if i == n:
        return m == n + 1
    if n == m:
        return s[i + 1:] == t[i + 1:]
    return s[i:] == t[i + 1:]
