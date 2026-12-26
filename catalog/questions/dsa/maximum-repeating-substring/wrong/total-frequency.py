def max_repeating(sequence: str, word: str) -> int:
    # Wrong: counts every position where word stands, even when other letters separate the copies
    return sequence.count(word)
