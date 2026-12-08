def count_words(s):
    counts = {}
    for word in s.split(" "):
        counts[word] = counts.get(word, 0) + 1
    return [f"{word} {n}" for word, n in counts.items()]
