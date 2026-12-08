def longest_word(words: list[str]) -> str:
    best = ""
    for word in words:
        built = all(word[:k] in words for k in range(1, len(word)))
        if built and (len(word) > len(best) or (len(word) == len(best) and word < best)):
            best = word
    return best
