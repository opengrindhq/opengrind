def is_valid(s: str) -> bool:
    # Wrong on purpose: only the first block is ever removed.
    return s.replace("abc", "", 1) == ""
