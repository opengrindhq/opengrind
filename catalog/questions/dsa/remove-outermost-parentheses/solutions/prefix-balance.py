def remove_outer_parentheses(s: str) -> str:
    out = []
    for i, c in enumerate(s):
        before = s[:i].count("(") - s[:i].count(")")
        after = before + (1 if c == "(" else -1)
        if (c == "(" and before > 0) or (c == ")" and after > 0):
            out.append(c)
    return "".join(out)
