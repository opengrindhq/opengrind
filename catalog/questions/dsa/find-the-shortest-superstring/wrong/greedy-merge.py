def shortest_superstring(words: list[str]) -> str:
    # Wrong on purpose: always glues the pair with the biggest overlap, and never looks at the rest.
    def overlap(a: str, b: str) -> int:
        for k in range(min(len(a), len(b)) - 1, 0, -1):
            if a.endswith(b[:k]):
                return k
        return 0

    parts = list(words)
    while len(parts) > 1:
        best = (-1, 0, 1)
        for i in range(len(parts)):
            for j in range(len(parts)):
                if i != j:
                    k = overlap(parts[i], parts[j])
                    if k > best[0]:
                        best = (k, i, j)
        k, i, j = best
        merged = parts[i] + parts[j][k:]
        parts = [p for idx, p in enumerate(parts) if idx not in (i, j)] + [merged]
    return parts[0]
