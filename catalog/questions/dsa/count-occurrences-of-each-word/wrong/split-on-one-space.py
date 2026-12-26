def count_words(s):
    pieces = s.split(" ")
    counts = {}
    for word in pieces:
        counts[word] = counts.get(word, 0) + 1
    return [f"{word} {n}" for word, n in counts.items()]
