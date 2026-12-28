def is_transformable(s: str, t: str) -> bool:
    # Build t from left to right. The digit t needs next slides left to position i, and it can only
    # pass bigger digits, so the first digit that isn't bigger must be the one t needs.
    row = list(s)
    for i in range(len(t)):
        digit = t[i]
        j = i
        while j < len(row) and row[j] > digit:
            j += 1
        if j == len(row) or row[j] != digit:
            return False
        row.insert(i, row.pop(j))
    return True
