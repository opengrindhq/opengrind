def add_minimum(word: str) -> int:
    # Wrong on purpose: a letter that comes earlier in abc than expected is treated as needing no insertions.
    expected = 0
    added = 0
    for ch in word:
        letter = ord(ch) - ord("a")
        difference = letter - expected
        gap = max(0, difference)
        added += gap
        expected = (letter + 1) % 3
    tail = (3 - expected) % 3
    total = added + tail
    return total
