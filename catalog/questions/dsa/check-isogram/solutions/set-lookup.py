def is_isogram(text: str) -> bool:
    seen = set()
    for letter in text:
        low = letter.lower()
        if not ('a' <= low <= 'z'):
            continue
        if low in seen:
            return False
        seen.add(low)
    return True
