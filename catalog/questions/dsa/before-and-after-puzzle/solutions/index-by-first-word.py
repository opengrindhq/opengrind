def before_and_after(phrases: list[str]) -> list[str]:
    words = [p.split() for p in phrases]
    by_first = {}
    for i, w in enumerate(words):
        by_first.setdefault(w[0], []).append(i)
    merged = set()
    for i, w in enumerate(words):
        last = w[-1]
        partners = by_first.get(last, [])
        for j in partners:
            if j != i:
                merged.add(" ".join(w + words[j][1:]))
    return sorted(merged)
