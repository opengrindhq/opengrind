def min_window_subsequence(s1, s2):
    m = len(s2)
    # latest[j]: the latest start in s1 of a match of the first j letters of s2, or -1 if none yet.
    latest = [-1] * (m + 1)
    shortest = begin = -1  # length and start of the best piece, or -1 if none yet
    for i, ch in enumerate(s1):
        latest[0] = i
        # Go backwards so latest[j - 1] still holds the value from before this letter.
        for j in range(m, 0, -1):
            if ch != s2[j - 1] or latest[j - 1] < 0:
                continue
            if j == m:
                start = latest[m - 1]
                length = i - start + 1
                if shortest < 0 or length < shortest or (length == shortest and start < begin):
                    shortest, begin = length, start
            latest[j] = max(latest[j], latest[j - 1])
    if shortest < 0:
        return ""
    return s1[begin:begin + shortest]
