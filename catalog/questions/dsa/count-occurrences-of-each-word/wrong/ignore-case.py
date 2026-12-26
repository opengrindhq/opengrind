def count_words(s):
    words = s.lower().split()
    counts = {}
    for word in words:
        counts[word] = counts.get(word, 0) + 1
    return [f"{word} {n}" for word, n in counts.items()]
