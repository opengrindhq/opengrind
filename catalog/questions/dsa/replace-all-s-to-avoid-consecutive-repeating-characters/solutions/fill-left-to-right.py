def modify_string(s: str) -> str:
    chars = list(s)
    for i, ch in enumerate(chars):
        if ch != "?":
            continue
        # The letter before is already final. A question mark after this one is not chosen yet, so it doesn't count.
        left = chars[i - 1] if i > 0 else ""
        right = chars[i + 1] if i + 1 < len(chars) and chars[i + 1] != "?" else ""
        chars[i] = next(c for c in "abc" if c != left and c != right)
    return "".join(chars)
