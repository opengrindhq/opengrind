def swap_pairs(s: str) -> str:
    # Wrong on purpose: the last letter of an odd-length string has no partner, so it is never added.
    out = []
    for i in range(0, len(s) - 1, 2):
        out.append(s[i + 1])
        out.append(s[i])
    return ''.join(out)
