def find_all_occurrences(s: str, words: list[str]) -> list[list[int]]:
    # Wrong on purpose: after a hit, resume past the whole word, so overlapping hits are lost.
    result = []
    for word in words:
        hits = []
        pos = s.find(word)
        while pos != -1:
            hits.append(pos)
            pos = s.find(word, pos + len(word))
        result.append(hits)
    return result
