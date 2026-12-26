def second_most_frequent(words: list[str]) -> str:
    counts = {}
    for word in words:
        counts[word] = counts.get(word, 0) + 1
    if len(counts) < 2:
        return ""
    # The distinct words, highest count first.
    ranked = sorted(counts, key=lambda word: counts[word], reverse=True)
    return ranked[1]
