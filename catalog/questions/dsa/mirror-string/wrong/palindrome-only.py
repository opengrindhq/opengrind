def is_mirror(s: str) -> bool:
    # Wrong on purpose: checks only that the string reads the same backwards.
    return s == s[::-1]
