def make_good(s: str) -> str:
    # Wrong on purpose: one left-to-right pass that never looks back at the letters it kept.
    out = []
    i = 0
    while i < len(s):
        if i + 1 < len(s) and s[i] != s[i + 1] and s[i].lower() == s[i + 1].lower():
            i += 2
        else:
            out.append(s[i])
            i += 1
    return "".join(out)
