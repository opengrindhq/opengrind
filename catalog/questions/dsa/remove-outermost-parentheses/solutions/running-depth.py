def remove_outer_parentheses(s: str) -> str:
    out = []
    depth = 0
    for c in s:
        if c == "(":
            if depth > 0:
                out.append(c)
            depth += 1
        else:
            depth -= 1
            if depth > 0:
                out.append(c)
    return "".join(out)
