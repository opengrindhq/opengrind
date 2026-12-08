def can_split(s: str) -> bool:
    seen = {}
    for ch in s:
        seen[ch] = seen.get(ch, 0) + 1
        if seen[ch] >= 3:
            return True
    return False
