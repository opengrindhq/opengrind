def min_window_subsequence(s1, s2):
    for i, ch in enumerate(s1):
        if ch != s2[0]:
            continue
        j = 0
        for k in range(i, len(s1)):
            if s1[k] == s2[j]:
                j += 1
                if j == len(s2):
                    return s1[i:k + 1]
    return ""
