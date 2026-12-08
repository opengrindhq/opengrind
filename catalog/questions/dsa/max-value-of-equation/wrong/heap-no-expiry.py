import heapq


def find_max_value_of_equation(points: list[list[int]], k: int) -> int:
    # Wrong on purpose: the heap never drops a point, even one that is out of range.
    best = None
    heap = []
    for xj, yj in points:
        if heap:
            score = -heap[0][0]
            value = score + yj + xj
            if best is None or value > best:
                best = value
        heapq.heappush(heap, (-(yj - xj), xj))
    return best
