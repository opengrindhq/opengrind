import heapq


def find_max_value_of_equation(points: list[list[int]], k: int) -> int:
    best = None
    heap = []  # (-(y - x), index): the best earlier point is on top
    for j, (xj, yj) in enumerate(points):
        # Drop earlier points from the top while they are too far away. x only grows, so they never come back.
        while heap and xj - points[heap[0][1]][0] > k:
            heapq.heappop(heap)
        if heap:
            score = -heap[0][0]
            value = score + yj + xj
            if best is None or value > best:
                best = value
        heapq.heappush(heap, (-(yj - xj), j))
    return best
