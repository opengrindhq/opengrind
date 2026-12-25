def is_acronym(words: list[str], s: str) -> bool:
    # Wrong on purpose: compares until the words or the letters run out, and never checks that the lengths match.
    for i, (word, letter) in enumerate(zip(words, s)):
        if word[0] != letter:
            return False
    return True
