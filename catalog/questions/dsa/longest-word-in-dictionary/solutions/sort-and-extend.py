def longest_word(words: list[str]) -> str:
    buildable = set()
    best = ""
    # Sorted order puts every shorter prefix before the words that extend it.
    for word in sorted(words):
        if len(word) == 1 or word[:-1] in buildable:
            buildable.add(word)
            if len(word) > len(best):
                best = word
    return best
