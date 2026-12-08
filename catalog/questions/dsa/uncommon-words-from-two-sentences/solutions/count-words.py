def uncommon_from_sentences(s1, s2):
    counts = {}
    for word in (s1 + " " + s2).split():
        counts[word] = counts.get(word, 0) + 1
    return [word for word, count in counts.items() if count == 1]
