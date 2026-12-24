def longest_word(words: list[str]) -> str:
    best = ""
    for word in words:
        prefixes = [word[:k] for k in range(1, len(word))]
        built = all(prefix in words for prefix in prefixes)
        if built and (len(word) > len(best) or (len(word) == len(best) and word < best)):
            best = word
    return best
