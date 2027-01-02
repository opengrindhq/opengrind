import heapq


def results_array(queries: list[list[int]], k: int) -> list[int]:
    kept = []  # a max-heap: heapq puts the smallest on top, so each distance goes in negated
    out = []
    for x, y in queries:
        distance = abs(x) + abs(y)
        heapq.heappush(kept, -distance)
        if len(kept) > k:
            heapq.heappop(kept)  # one too many, so the farthest leaves
        answer = -kept[0] if len(kept) == k else -1
        out.append(answer)
    return out
