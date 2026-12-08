def h_index(citations: list[int]) -> int:
    n = len(citations)
    buckets = [0] * (n + 1)
    for c in citations:
        buckets[min(c, n)] += 1
    reached = 0
    for h in range(n, -1, -1):
        reached += buckets[h]
        if reached >= h:
            return h
    return 0
