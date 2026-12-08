import heapq


def last_stone_weight(stones: list[int]) -> int:
    # Wrong on purpose: always smashes the two heaviest stones, as in the simpler version of the game.
    heap = [-w for w in stones]
    heapq.heapify(heap)
    while len(heap) > 1:
        a = -heapq.heappop(heap)
        b = -heapq.heappop(heap)
        if a != b:
            heapq.heappush(heap, -(a - b))
    return -heap[0] if heap else 0
