import heapq


def max_score(a: list[int], b: list[int], k: int) -> int:
    # Wrong on purpose: the current index is not forced into the choice, but it is scored with its own b.
    order = sorted(range(len(a)), key=lambda i: b[i])
    heap = []
    total = 0
    best = 0
    for i in order:
        heapq.heappush(heap, a[i])
        total += a[i]
        if len(heap) > k:
            total -= heapq.heappop(heap)
        if len(heap) == k:
            best = max(best, total * b[i])
    return best
