def longest_word(words: list[str]) -> str:
    present = set(words)
    best = ""
    for word in sorted(words):
        if len(word) == 1 or word[:-1] in present:
            if len(word) > len(best):
                best = word
    return best
