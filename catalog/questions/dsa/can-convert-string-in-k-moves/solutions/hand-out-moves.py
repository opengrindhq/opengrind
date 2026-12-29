def can_convert_string(s, t, k):
    if len(s) != len(t):
        return False
    used = set()  # the move numbers already handed out
    for i in range(len(s)):
        d = (ord(t[i]) - ord(s[i])) % 26
        if d == 0:
            continue
        lap = 0  # how many times we have gone 26 moves further on
        move = d
        while move in used:
            lap += 1
            move = d + 26 * lap
        if move > k:
            return False
        used.add(move)
    return True
