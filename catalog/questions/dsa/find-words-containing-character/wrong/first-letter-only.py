def find_words_containing(words: list[str], x: str) -> list[int]:
    # Wrong on purpose: only the first letter of each word is looked at.
    return [i for i, w in enumerate(words) if w[0] == x]
