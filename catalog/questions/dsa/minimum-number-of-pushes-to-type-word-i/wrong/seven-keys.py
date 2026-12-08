def minimum_pushes(word: str) -> int:
    # Wrong on purpose: only keys 2 to 8 are counted, so every press level holds seven letters.
    total = 0
    for i in range(len(word)):
        total += i // 7 + 1
    return total
