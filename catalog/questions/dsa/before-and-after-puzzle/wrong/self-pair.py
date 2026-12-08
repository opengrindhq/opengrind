def before_and_after(phrases: list[str]) -> list[str]:
    # Wrong on purpose: a phrase may pair with itself.
    words = [p.split() for p in phrases]
    by_first = {}
    for j, w in enumerate(words):
        by_first.setdefault(w[0], []).append(j)
    merged = set()
    for wi in words:
        for j in by_first.get(wi[-1], []):
            merged.add(' '.join(wi + words[j][1:]))
    return sorted(merged)
