def modify_string(s: str) -> str:
    # Wrong on purpose: neighbours are read from the original string, so filled marks are not seen.
    out = list(s)
    for i, ch in enumerate(s):
        if ch != "?":
            continue
        left = s[i - 1] if i > 0 and s[i - 1] != "?" else ""
        right = s[i + 1] if i + 1 < len(s) and s[i + 1] != "?" else ""
        out[i] = next(c for c in "abc" if c != left and c != right)
    return "".join(out)
