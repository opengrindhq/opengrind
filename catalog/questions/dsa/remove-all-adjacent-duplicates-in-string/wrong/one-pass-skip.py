def remove_duplicates(s: str) -> str:
    # Wrong on purpose: one left-to-right pass. A pair cancelled here never exposes a new pair to its left.
    out = []
    i = 0
    while i < len(s):
        if i + 1 < len(s) and s[i] == s[i + 1]:
            i += 2
        else:
            out.append(s[i])
            i += 1
    return "".join(out)
