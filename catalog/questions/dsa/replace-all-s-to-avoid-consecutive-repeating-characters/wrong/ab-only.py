def modify_string(s: str) -> str:
    # Wrong on purpose: only a and b are ever tried, so a mark between a and b has no legal letter.
    chars = list(s)
    for i, ch in enumerate(chars):
        if ch != "?":
            continue
        left = chars[i - 1] if i > 0 else ""
        right = chars[i + 1] if i + 1 < len(chars) and chars[i + 1] != "?" else ""
        chars[i] = next((c for c in "ab" if c != left and c != right), "a")
    return "".join(chars)
