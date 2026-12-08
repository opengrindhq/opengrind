def h_index(citations: list[int]) -> int:
    # Wrong on purpose: counts are capped one short of the number of papers.
    n = len(citations)
    buckets = [0] * n
    for c in citations:
        buckets[min(c, n - 1)] += 1
    reached = 0
    for h in range(n - 1, -1, -1):
        reached += buckets[h]
        if reached >= h:
            return h
    return 0
