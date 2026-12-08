def find_words_containing(words: list[str], x: str) -> list[int]:
    # Wrong on purpose: stops at the first matching word.
    for i, w in enumerate(words):
        if x in w:
            return [i]
    return []
