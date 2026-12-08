def is_acronym(words: list[str], s: str) -> bool:
    # Wrong on purpose: compares in step and never checks that the lengths match.
    return all(word[0] == letter for word, letter in zip(words, s))
