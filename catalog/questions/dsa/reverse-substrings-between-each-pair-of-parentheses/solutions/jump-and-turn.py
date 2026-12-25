def reverse_parentheses(s: str) -> str:
    partner = [0] * len(s)
    opened = []
    for i, ch in enumerate(s):
        if ch == "(":
            opened.append(i)
        elif ch == ")":
            j = opened.pop()
            partner[i], partner[j] = j, i
    out = []
    i, step = 0, 1
    while i < len(s):
        if s[i] in "()":
            mate = partner[i]
            i = mate
            step = -step
        else:
            out.append(s[i])
        i += step
    return "".join(out)
