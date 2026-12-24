def longest_word(words: list[str]) -> str:
    ordered = sorted(words)  # every prefix now comes before the words that extend it
    buildable = set()
    best = ""
    for word in ordered:
        shorter = word[:-1]
        if len(word) == 1 or shorter in buildable:
            buildable.add(word)
            if len(word) > len(best):
                best = word
    return best
