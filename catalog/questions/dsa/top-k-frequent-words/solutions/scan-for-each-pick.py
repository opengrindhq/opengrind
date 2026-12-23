def top_k_frequent(words: list[str], k: int) -> list[str]:
    counts = {}
    for word in words:
        counts[word] = counts.get(word, 0) + 1
    chosen = []
    taken = set()
    for _ in range(k):
        best = None
        for word in counts:
            if word in taken:
                continue
            if best is None or counts[word] > counts[best] or (counts[word] == counts[best] and word < best):
                best = word
        chosen.append(best)
        taken.add(best)
    return chosen
