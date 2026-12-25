def count_words(words1: list[str], words2: list[str]) -> int:
    seen_in_second = set(words2)
    counts = {}
    for w in words1:
        counts[w] = counts.get(w, 0) + 1
    total = 0
    for word, c in counts.items():
        if c == 1 and word in seen_in_second:
            total += 1
    return total
