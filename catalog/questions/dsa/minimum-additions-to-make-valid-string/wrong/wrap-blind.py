def add_minimum(word: str) -> int:
    # Wrong on purpose: a letter that comes earlier in abc than expected is treated as needing no insertions.
    expected = 0
    added = 0
    for ch in word:
        letter = ord(ch) - ord("a")
        added += max(0, letter - expected)
        expected = (letter + 1) % 3
    added += (3 - expected) % 3
    return added
