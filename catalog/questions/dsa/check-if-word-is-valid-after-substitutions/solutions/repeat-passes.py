def is_valid(s: str) -> bool:
    changed = True
    while changed and s:
        changed = False
        out = []
        i = 0
        while i < len(s):
            if s[i:i + 3] == "abc":
                i += 3
                changed = True
            else:
                out.append(s[i])
                i += 1
        s = "".join(out)
    return s == ""
