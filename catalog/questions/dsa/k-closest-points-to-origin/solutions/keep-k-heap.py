import heapq


def k_closest(points, k):
    heap = []  # (-d, x, y): the farthest kept point sits on top
    for x, y in points:
        d = x * x + y * y
        heapq.heappush(heap, (-d, x, y))
        if len(heap) > k:
            heapq.heappop(heap)
    return [[x, y] for _, x, y in heap]
