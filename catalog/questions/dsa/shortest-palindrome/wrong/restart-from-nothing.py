def shortest_palindrome(s):
    # Wrong on purpose: after a mismatch the match restarts at zero letters, not at the shorter match that still holds.
    t = s + "#" + s[::-1]
    k = 0
    for i in range(len(s) + 1, len(t)):
        if t[i] != t[k]:
            k = 0
        if t[i] == t[k]:
            k += 1
    return s[k:][::-1] + s
