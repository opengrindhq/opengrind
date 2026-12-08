def min_window_subsequence(s1, s2):
    m = len(s2)
    # best[j]: the latest start in s1 of a match of the first j letters of s2, or -1 if none yet.
    best = [-1] * (m + 1)
    answer = None  # (length, start)
    for i, ch in enumerate(s1):
        best[0] = i
        # Go backwards so best[j - 1] still holds the value from before this letter.
        for j in range(m, 0, -1):
            if ch != s2[j - 1] or best[j - 1] < 0:
                continue
            if j == m:
                candidate = (i - best[m - 1] + 1, best[m - 1])
                if answer is None or candidate < answer:
                    answer = candidate
            best[j] = max(best[j], best[j - 1])
    if answer is None:
        return ""
    length, start = answer
    return s1[start:start + length]
