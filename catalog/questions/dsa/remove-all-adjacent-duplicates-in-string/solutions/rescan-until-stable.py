def remove_duplicates(s: str) -> str:
    changed = True
    while changed:
        changed = False
        out = []
        i = 0
        while i < len(s):
            if i + 1 < len(s) and s[i] == s[i + 1]:
                i += 2
                changed = True
            else:
                out.append(s[i])
                i += 1
        s = "".join(out)
    return s
