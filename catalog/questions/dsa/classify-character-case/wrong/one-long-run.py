def classify_character_case(ch: str) -> int:
    # Wrong on purpose: treats everything from A to z as a letter.
    if 'A' <= ch <= 'Z':
        return 1
    if 'A' <= ch <= 'z':
        return 0
    return -1
