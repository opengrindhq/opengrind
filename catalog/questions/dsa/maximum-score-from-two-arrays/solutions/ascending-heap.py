import heapq


def max_score(a: list[int], b: list[int], k: int) -> int:
    order = sorted(range(len(a)), key=lambda i: b[i])
    heap = []
    total = 0
    best = 0
    for i in order:
        if len(heap) == k - 1:
            best = max(best, (total + a[i]) * b[i])
        heapq.heappush(heap, a[i])
        total += a[i]
        if len(heap) > k - 1:
            total -= heapq.heappop(heap)
    return best
