def is_subsequence(s, t):
    # Wrong on purpose: compares s with the start of t, letter by letter, by position.
    if len(s) > len(t):
        return False
    return all(s[i] == t[i] for i in range(len(s)))
