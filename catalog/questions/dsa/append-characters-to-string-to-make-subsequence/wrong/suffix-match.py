def append_characters(s: str, t: str) -> int:
    # Wrong on purpose: matches t against s from the end of both strings.
    i, j = len(s) - 1, len(t) - 1
    while i >= 0 and j >= 0:
        c = s[i]
        if c == t[j]:
            j -= 1
        i -= 1
    return j + 1
