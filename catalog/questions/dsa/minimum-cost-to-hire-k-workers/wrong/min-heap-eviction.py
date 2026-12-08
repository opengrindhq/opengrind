import heapq


def mincost_to_hire_workers(quality: list[int], wage: list[int], k: int) -> float:
    # Wrong on purpose: when the group grows past k, it drops the lowest quality instead of the highest.
    order = sorted(range(len(quality)), key=lambda i: wage[i] / quality[i])
    heap: list[int] = []  # a min-heap of qualities
    total = 0
    best = float("inf")
    for i in order:
        rate = wage[i] / quality[i]
        heapq.heappush(heap, quality[i])
        total += quality[i]
        if len(heap) > k:
            total -= heapq.heappop(heap)
        if len(heap) == k:
            best = min(best, rate * total)
    return best
