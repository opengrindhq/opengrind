def is_subsequence(s, t):
    for c in s:
        k = t.find(c)
        if k == -1:
            return False
        t = t[k + 1:]
    return True
