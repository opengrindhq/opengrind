import heapq


def results_array(queries: list[list[int]], k: int) -> list[int]:
    kept = []  # stored negated, so the top is the largest distance kept
    out = []
    for x, y in queries:
        heapq.heappush(kept, -(abs(x) + abs(y)))
        if len(kept) > k:
            heapq.heappop(kept)  # drop the farthest of the k nearest
        out.append(-kept[0] if len(kept) == k else -1)
    return out
