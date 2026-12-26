def uncommon_from_sentences(s1: str, s2: str) -> list[str]:
    words = (s1 + " " + s2).split()  # one list, so both sentences share one count
    counts = {}
    for word in words:
        counts[word] = counts.get(word, 0) + 1
    result = []
    for word, count in counts.items():
        if count == 1:
            result.append(word)
    return result
