def sparse_search(words: list[str], target: str) -> int:
    for i, word in enumerate(words):
        if word == target:
            return i
    return -1
