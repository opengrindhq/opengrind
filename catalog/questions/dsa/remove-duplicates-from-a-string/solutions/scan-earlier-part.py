def remove_duplicates(s: str) -> str:
    out = []
    for i, ch in enumerate(s):
        j = 0
        while j < i and s[j] != ch:
            j += 1
        if j == i:
            out.append(ch)
    return "".join(out)
