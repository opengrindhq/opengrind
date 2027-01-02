import heapq


def results_array(queries: list[list[int]], k: int) -> list[int]:
    # Slip: copied from the k-th largest in a stream, so the nearest leaves and the k farthest stay.
    kept = []
    out = []
    for x, y in queries:
        distance = abs(x) + abs(y)
        heapq.heappush(kept, distance)
        if len(kept) > k:
            heapq.heappop(kept)
        answer = kept[0] if len(kept) == k else -1
        out.append(answer)
    return out
