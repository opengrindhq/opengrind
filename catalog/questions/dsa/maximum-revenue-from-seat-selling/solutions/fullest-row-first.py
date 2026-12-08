import heapq


def max_revenue(vacant_seats: list[int], fans: int) -> int:
    heap = [-seats for seats in vacant_seats if seats > 0]
    heapq.heapify(heap)
    total = 0
    for _ in range(fans):
        seats = -heapq.heappop(heap)
        total += seats
        if seats > 1:
            heapq.heappush(heap, -(seats - 1))
    return total
