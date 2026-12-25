def is_acronym(words: list[str], s: str) -> bool:
    # Wrong on purpose: checks that each letter starts some word, ignoring order and count.
    first_letters = {word[0] for word in words}
    for i, letter in enumerate(s):
        if letter not in first_letters:
            return False
    return True
