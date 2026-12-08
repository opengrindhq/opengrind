def swap_pairs(s: str) -> str:
    # Wrong on purpose: the leftover last character of an odd-length string is dropped.
    out = []
    for i in range(0, len(s) - 1, 2):
        out.append(s[i + 1])
        out.append(s[i])
    return ''.join(out)
