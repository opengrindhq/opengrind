def before_and_after(phrases: list[str]) -> list[str]:
    words = [p.split() for p in phrases]
    by_first = {}
    for j, w in enumerate(words):
        by_first.setdefault(w[0], []).append(j)
    merged = set()
    for i, wi in enumerate(words):
        for j in by_first.get(wi[-1], []):
            if j != i:
                merged.add(' '.join(wi + words[j][1:]))
    return sorted(merged)
