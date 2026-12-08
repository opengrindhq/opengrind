def count_words(words1: list[str], words2: list[str]) -> int:
    return len(set(words1) & set(words2))
