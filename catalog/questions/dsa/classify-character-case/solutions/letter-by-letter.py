def classify_character_case(ch: str) -> int:
    for i in range(26):
        upper = chr(ord('A') + i)
        lower = chr(ord('a') + i)
        if ch == upper:
            return 1
        if ch == lower:
            return 0
    return -1
