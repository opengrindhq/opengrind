def is_acronym(words: list[str], s: str) -> bool:
    # Wrong on purpose: compares the last letter of each word.
    if len(words) != len(s):
        return False
    return all(word[-1] == s[i] for i, word in enumerate(words))
