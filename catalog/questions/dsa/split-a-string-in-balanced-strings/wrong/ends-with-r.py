def balanced_string_split(s):
    # Wrong on purpose: only counts a piece that closes on an R.
    pieces = 0
    difference = 0
    for ch in s:
        difference += 1 if ch == "L" else -1
        if difference == 0 and ch == "R":
            pieces += 1
    return pieces
