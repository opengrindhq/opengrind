def split_words_by_separator(words: list[str], separator: str) -> list[str]:
    # Wrong on purpose: every piece goes in, including the empty ones.
    result = []
    for word in words:
        result.extend(word.split(separator))
    return result
