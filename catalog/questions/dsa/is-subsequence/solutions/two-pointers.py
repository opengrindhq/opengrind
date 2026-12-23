def is_subsequence(s, t):
    # i: how many letters of s are found, so s[i] is the letter needed next.
    i = 0
    for j, c in enumerate(t):
        if i < len(s) and s[i] == c:
            i += 1
    return i == len(s)
