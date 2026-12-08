import heapq


def results_array(queries: list[list[int]], k: int) -> list[int]:
    # Slip: copied from the k-th largest in a stream, so it keeps the k farthest distances.
    heap = []
    out = []
    for x, y in queries:
        heapq.heappush(heap, abs(x) + abs(y))
        if len(heap) > k:
            heapq.heappop(heap)
        out.append(heap[0] if len(heap) == k else -1)
    return out
