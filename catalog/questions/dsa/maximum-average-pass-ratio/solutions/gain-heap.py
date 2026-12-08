import heapq


def max_average_ratio(classes: list[list[int]], extra_students: int) -> float:
    def gain(p: int, t: int) -> float:
        # How much the class's ratio rises if one more student passes.
        return (p + 1) / (t + 1) - p / t

    # Max-heap by gain, stored as negated gains.
    heap = [(-gain(p, t), p, t) for p, t in classes]
    heapq.heapify(heap)
    for _ in range(extra_students):
        _, p, t = heapq.heappop(heap)
        p, t = p + 1, t + 1
        heapq.heappush(heap, (-gain(p, t), p, t))
    return sum(p / t for _, p, t in heap) / len(heap)
