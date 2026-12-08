def is_substring_present(s: str) -> bool:
    # Wrong on purpose: only says yes when the whole string reads the same backwards.
    return len(s) >= 2 and s == s[::-1]
