def balanced_string_split(s):
    # Wrong on purpose: treats every change of letter as the end of a piece.
    return sum(1 for a, b in zip(s, s[1:]) if a != b)
