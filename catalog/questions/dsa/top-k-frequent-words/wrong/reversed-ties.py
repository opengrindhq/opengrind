def top_k_frequent(words: list[str], k: int) -> list[str]:
    # Wrong on purpose: the whole sort is reversed, so ties come out in reverse alphabetical order.
    counts = {}
    for w in words:
        counts[w] = counts.get(w, 0) + 1
    ranked = sorted(counts, key=lambda w: (counts[w], w), reverse=True)
    return ranked[:k]
