def is_acronym(words: list[str], s: str) -> bool:
    if len(words) != len(s):
        return False
    for i, word in enumerate(words):
        if word[0] != s[i]:
            return False
    return True
