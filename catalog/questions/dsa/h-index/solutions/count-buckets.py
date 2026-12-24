def h_index(citations: list[int]) -> int:
    n = len(citations)
    buckets = [0] * (n + 1)
    for c in citations:
        bucket = min(c, n)  # h never goes above n, so a larger count can share the top bucket
        buckets[bucket] += 1
    reached = 0  # papers with at least h citations
    for h in range(n, -1, -1):
        reached += buckets[h]
        if reached >= h:
            return h
    return 0
