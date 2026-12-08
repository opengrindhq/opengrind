def min_insertions(s):
    # Treats every closing bracket as a full match on its own, so a lone one is never paired up.
    insertions = 0
    opens = 0
    for ch in s:
        if ch == "(":
            opens += 1
        elif opens > 0:
            opens -= 1
        else:
            insertions += 1
    return insertions + 2 * opens
