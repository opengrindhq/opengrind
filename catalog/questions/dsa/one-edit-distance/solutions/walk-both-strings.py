def one_edit_distance(s: str, t: str) -> bool:
    n, m = len(s), len(t)
    if abs(n - m) > 1:
        return False
    if n > m:
        s, t, n, m = t, s, m, n
    i = 0
    while i < n and s[i] == t[i]:
        i += 1
    if i == n:
        # s is a prefix of t: one edit only if t has one extra character at the end.
        return m == n + 1
    # Same length: skip the mismatch in both. Otherwise skip it in the longer string only.
    ps = i + 1 if n == m else i
    pt = i + 1
    while ps < n:
        if s[ps] != t[pt]:
            return False
        ps += 1
        pt += 1
    return True
