def repeated_substring_pattern(s: str) -> bool:
    # Wrong on purpose: searches the doubled string without dropping its first and last letters.
    return (s + s).find(s, 1) != -1
