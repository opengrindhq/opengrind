def balanced_string_split(s):
    pieces = 0
    difference = 0
    for ch in s:
        difference += 1 if ch == "L" else -1
        # Zero means the piece since the last cut has equal L and R.
        if difference == 0:
            pieces += 1
    return pieces
