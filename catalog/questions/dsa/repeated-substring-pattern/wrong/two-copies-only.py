def repeated_substring_pattern(s: str) -> bool:
    # Wrong on purpose: only checks for exactly two copies of the block.
    n = len(s)
    if n % 2:
        return False
    return s[: n // 2] == s[n // 2 :]
