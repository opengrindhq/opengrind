def modify_string(s: str) -> str:
    # Wrong on purpose: only the letter before each mark is checked.
    chars = list(s)
    for i, ch in enumerate(chars):
        if ch != "?":
            continue
        left = chars[i - 1] if i > 0 else ""
        chars[i] = next(c for c in "abc" if c != left)
    return "".join(chars)
