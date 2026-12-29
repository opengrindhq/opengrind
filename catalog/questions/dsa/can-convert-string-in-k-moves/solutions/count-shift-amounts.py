def can_convert_string(s, t, k):
    if len(s) != len(t):
        return False
    needed = [0] * 26  # needed[d] counts the positions that must shift by exactly d
    for i in range(len(s)):
        d = (ord(t[i]) - ord(s[i])) % 26
        if d:
            needed[d] += 1
    for d in range(1, 26):
        # Moves d, d + 26, d + 52 and so on, up to k, can each shift by d.
        usable = (k - d) // 26 + 1 if k >= d else 0
        if needed[d] > usable:
            return False
    return True
