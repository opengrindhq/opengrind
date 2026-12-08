def remove_invalid_parentheses(s: str) -> list[str]:
    # Wrong on purpose: every search result is kept, so the same string can be returned twice.
    extra_open = 0
    extra_close = 0
    for c in s:
        if c == "(":
            extra_open += 1
        elif c == ")":
            if extra_open:
                extra_open -= 1
            else:
                extra_close += 1

    found = []
    kept = []

    def walk(i, drop_open, drop_close, depth):
        if i == len(s):
            if drop_open == 0 and drop_close == 0 and depth == 0:
                found.append("".join(kept))
            return
        c = s[i]
        if c not in "()":
            kept.append(c)
            walk(i + 1, drop_open, drop_close, depth)
            kept.pop()
            return
        if c == "(" and drop_open:
            walk(i + 1, drop_open - 1, drop_close, depth)
        if c == ")" and drop_close:
            walk(i + 1, drop_open, drop_close - 1, depth)
        if c == "(":
            kept.append(c)
            walk(i + 1, drop_open, drop_close, depth + 1)
            kept.pop()
        elif depth:
            kept.append(c)
            walk(i + 1, drop_open, drop_close, depth - 1)
            kept.pop()

    walk(0, extra_open, extra_close, 0)
    return found
