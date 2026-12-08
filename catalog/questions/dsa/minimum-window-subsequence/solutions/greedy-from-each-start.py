def min_window_subsequence(s1, s2):
    best = None  # (length, start)
    n, m = len(s1), len(s2)
    for start in range(n):
        if s1[start] != s2[0]:
            continue
        j = 0
        for k in range(start, n):
            if s1[k] == s2[j]:
                j += 1
                if j == m:
                    candidate = (k - start + 1, start)
                    if best is None or candidate < best:
                        best = candidate
                    break
    if best is None:
        return ""
    length, start = best
    return s1[start:start + length]
