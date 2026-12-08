def repeated_character(s: str) -> str:
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    best_char = s[0]
    best_count = 0
    for ch, count in counts.items():
        if count > best_count:
            best_count = count
            best_char = ch
    return best_char
