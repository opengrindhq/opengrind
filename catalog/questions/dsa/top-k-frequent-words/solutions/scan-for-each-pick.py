def top_k_frequent(words: list[str], k: int) -> list[str]:
    counts = {}
    for w in words:
        counts[w] = counts.get(w, 0) + 1
    chosen = []
    taken = set()
    for _ in range(k):
        best = None
        for w in counts:
            if w in taken:
                continue
            if best is None or counts[w] > counts[best] or (counts[w] == counts[best] and w < best):
                best = w
        chosen.append(best)
        taken.add(best)
    return chosen
