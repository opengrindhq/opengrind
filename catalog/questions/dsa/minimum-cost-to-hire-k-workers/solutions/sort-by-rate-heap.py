import heapq


def mincost_to_hire_workers(quality: list[int], wage: list[int], k: int) -> float:
    n = len(quality)
    rates = [wage[i] / quality[i] for i in range(n)]  # the least each worker takes per unit of quality
    order = sorted(range(n), key=lambda i: rates[i])
    heap: list[tuple[int, int]] = []  # (-quality, worker): negated, so heap[0] is the largest quality in the group
    total = 0
    best = float("inf")
    for i in order:
        rate = rates[i]  # the highest rate so far, so everyone in the heap accepts it
        heapq.heappush(heap, (-quality[i], i))
        total += quality[i]
        if len(heap) > k:
            dropped = -heapq.heappop(heap)[0]
            total -= dropped
        if len(heap) == k:
            cost = rate * total
            best = min(best, cost)
    return best
