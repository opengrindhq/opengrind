def max_repeating(sequence: str, word: str) -> int:
    # Wrong: counts total occurrences instead of requiring them to be contiguous
    return sequence.count(word)
