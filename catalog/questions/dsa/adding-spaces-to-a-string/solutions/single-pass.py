def add_spaces(s: str, spaces: list[int]) -> str:
    out = []
    p = 0
    for i, ch in enumerate(s):
        if p < len(spaces) and spaces[p] == i:
            out.append(" ")
            p += 1
        out.append(ch)
    return "".join(out)
