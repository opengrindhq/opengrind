def is_subsequence(s, t):
    rest = t
    for c in s:
        k = rest.find(c)
        if k == -1:
            return False
        # Cut just after the match: the next letter of s must come later.
        rest = rest[k + 1:]
    return True
