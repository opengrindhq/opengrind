# Wrong on purpose: always joins the two longest sticks (a max-heap built from negated lengths).
import heapq


def connect_sticks(sticks):
    heap = [-s for s in sticks]
    heapq.heapify(heap)
    total = 0
    while len(heap) > 1:
        a = -heapq.heappop(heap)
        b = -heapq.heappop(heap)
        total += a + b
        heapq.heappush(heap, -(a + b))
    return total
