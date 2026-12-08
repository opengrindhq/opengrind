def is_alien_sorted(words: list[str], order: str) -> bool:
    # Wrong on purpose: compares the words as ordinary text and ignores the custom order.
    return all(a <= b for a, b in zip(words, words[1:]))
