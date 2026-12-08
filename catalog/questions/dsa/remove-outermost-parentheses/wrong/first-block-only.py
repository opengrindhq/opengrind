def remove_outer_parentheses(s: str) -> str:
    # Wrong on purpose: strips only the first block and leaves the rest untouched.
    depth = 0
    for i, c in enumerate(s):
        depth += 1 if c == "(" else -1
        if depth == 0:
            return s[1:i] + s[i + 1:]
    return s
