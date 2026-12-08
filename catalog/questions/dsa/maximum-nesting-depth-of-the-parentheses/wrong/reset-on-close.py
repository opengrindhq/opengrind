def max_depth(s):
    # Wrong on purpose: a closing parenthesis resets the level to zero instead of stepping back one.
    depth = 0
    best = 0
    for ch in s:
        if ch == "(":
            depth += 1
            best = max(best, depth)
        elif ch == ")":
            depth = 0
    return best
