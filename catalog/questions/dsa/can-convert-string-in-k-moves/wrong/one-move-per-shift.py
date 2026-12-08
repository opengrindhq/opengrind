def can_convert_string(s, t, k):
    # Wrong on purpose: each shift amount gets only the move with that number, never a later move with the same residue.
    if len(s) != len(t):
        return False
    needed = [0] * 26
    for a, b in zip(s, t):
        d = (ord(b) - ord(a)) % 26
        if d:
            needed[d] += 1
    for d in range(1, 26):
        if needed[d] > 1:
            return False
        if needed[d] == 1 and d > k:
            return False
    return True
