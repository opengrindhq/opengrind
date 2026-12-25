def is_valid(s: str) -> bool:
    # Wrong on purpose: only the first block is ever taken out.
    return s.replace("abc", "", 1) == ""
