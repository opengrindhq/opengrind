def first_uniq_char(s):
    # Wrong on purpose: only the two neighbours are compared, not the whole string.
    for i, c in enumerate(s):
        left = s[i - 1] if i > 0 else None
        right = s[i + 1] if i + 1 < len(s) else None
        if c != left and c != right:
            return i
    return -1
