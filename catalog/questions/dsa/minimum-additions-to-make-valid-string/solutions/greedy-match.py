def add_minimum(word: str) -> int:
    expected = 0  # the position in abc that the next letter of the word has to land on
    added = 0
    for ch in word:
        letter = ord(ch) - ord("a")
        # The letters from the expected position forward to this one, going around the cycle, must be inserted.
        gap = (letter - expected) % 3
        added += gap
        expected = (letter + 1) % 3
    # Finish the last block of abc.
    tail = (3 - expected) % 3
    added += tail
    return added
