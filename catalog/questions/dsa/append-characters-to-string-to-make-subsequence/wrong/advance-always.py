def append_characters(s: str, t: str) -> int:
    # Wrong on purpose: moves along t for every letter of s, without checking that the letters match.
    matched = 0
    for _ in s:
        if matched < len(t):
            matched += 1
    return len(t) - matched
