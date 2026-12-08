def classify_character_case(ch: str) -> int:
    # Wrong on purpose: the lowercase range leaves out z.
    if 'A' <= ch <= 'Z':
        return 1
    if 'a' <= ch < 'z':
        return 0
    return -1
