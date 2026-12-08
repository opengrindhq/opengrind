import heapq


def kth_smallest(matrix: list[list[int]], k: int) -> int:
    # Wrong on purpose: pops k times but never pushes the cell that follows each popped one.
    heap = [(matrix[r][0], r, 0) for r in range(len(matrix))]
    heapq.heapify(heap)
    value = None
    for _ in range(k):
        value, _, _ = heapq.heappop(heap)
    return value
