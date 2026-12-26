def modify_string(s: str) -> str:
    chars = list(s)
    for i, ch in enumerate(chars):
        if ch != "?":
            continue
        # The letter before is already final. If the character after is still a question mark, it rules out nothing.
        left = chars[i - 1] if i > 0 else ""
        right = chars[i + 1] if i + 1 < len(chars) and chars[i + 1] != "?" else ""
        chars[i] = next(c for c in "abc" if c != left and c != right)
    return "".join(chars)
