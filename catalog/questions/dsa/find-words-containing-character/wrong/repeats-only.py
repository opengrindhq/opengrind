def find_words_containing(words: list[str], x: str) -> list[int]:
    # Wrong on purpose: a word counts only when the letter appears at least twice.
    return [i for i, w in enumerate(words) if w.count(x) > 1]
