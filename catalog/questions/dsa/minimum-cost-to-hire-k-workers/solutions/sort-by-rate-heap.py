import heapq


def mincost_to_hire_workers(quality: list[int], wage: list[int], k: int) -> float:
    # Sweep workers from the lowest rate (wage per quality) to the highest. Each worker swept is the
    # highest rate so far, so the whole group can be paid at that rate.
    order = sorted(range(len(quality)), key=lambda i: wage[i] / quality[i])
    heap: list[int] = []  # negated qualities of the group, so the heap's top is the largest quality
    total = 0
    best = float("inf")
    for i in order:
        rate = wage[i] / quality[i]
        heapq.heappush(heap, -quality[i])
        total += quality[i]
        if len(heap) > k:
            total += heapq.heappop(heap)  # removes the largest quality from the total
        if len(heap) == k:
            best = min(best, rate * total)
    return best
