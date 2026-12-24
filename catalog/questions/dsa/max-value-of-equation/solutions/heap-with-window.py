import heapq


def find_max_value_of_equation(points: list[list[int]], k: int) -> int:
    best = None
    early = []  # early[i] = y - x: what point i adds as the earlier point of a pair
    heap = []  # (-early score, index): the highest early score is on top
    for j, (xj, yj) in enumerate(points):
        early.append(yj - xj)
        late = yj + xj  # what point j adds as the later point of a pair
        # Drop the top while it is too far away. x only grows, so it never comes back in reach.
        while heap and xj - points[heap[0][1]][0] > k:
            expired = heapq.heappop(heap)[1]
        if heap:
            i = heap[0][1]
            value = early[i] + late
            if best is None or value > best:
                best = value
        heapq.heappush(heap, (-early[j], j))
    return best
