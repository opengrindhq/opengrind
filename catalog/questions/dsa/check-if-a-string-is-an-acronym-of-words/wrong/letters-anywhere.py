def is_acronym(words: list[str], s: str) -> bool:
    # Wrong on purpose: checks that each letter starts some word, ignoring order and count.
    first_letters = {word[0] for word in words}
    return all(letter in first_letters for letter in s)
