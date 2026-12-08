def is_isogram(text: str) -> bool:
    seen = set()
    for ch in text.lower():
        if not ('a' <= ch <= 'z'):
            continue
        if ch in seen:
            return False
        seen.add(ch)
    return True
