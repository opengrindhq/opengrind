import heapq


def connect_sticks(sticks):
    heap = list(sticks)
    heapq.heapify(heap)  # a min-heap: heap[0] is always the shortest stick
    total = 0
    while len(heap) > 1:
        shorter = heapq.heappop(heap)
        longer = heapq.heappop(heap)
        joined = shorter + longer
        total += joined
        heapq.heappush(heap, joined)
    return total
