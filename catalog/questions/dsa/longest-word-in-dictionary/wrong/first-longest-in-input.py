def longest_word(words: list[str]) -> str:
    buildable = set()
    for word in sorted(words):
        if len(word) == 1 or word[:-1] in buildable:
            buildable.add(word)
    best = ""
    for word in words:
        if word in buildable and len(word) > len(best):
            best = word
    return best
