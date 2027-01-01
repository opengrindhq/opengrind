def min_time_to_type(word: str) -> int:
    # Wrong on purpose: measures only the straight distance along the alphabet, never the way round the circle.
    total = 0
    pos = 0
    for ch in word:
        target = ord(ch) - ord("a")
        gap = abs(target - pos)
        total += gap + 1
        pos = target
    return total
