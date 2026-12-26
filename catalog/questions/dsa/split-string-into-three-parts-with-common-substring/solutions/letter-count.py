def can_split(s: str) -> bool:
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
        if counts[ch] >= 3:
            return True
    return False
