import heapq


def kth_smallest(matrix: list[list[int]], k: int) -> int:
    n = len(matrix)
    # The front of a row is its first cell not taken yet. Only the fronts are kept.
    heap = [(matrix[r][0], r, 0) for r in range(n)]
    heapq.heapify(heap)
    value = None
    for _ in range(k):
        value, r, c = heapq.heappop(heap)
        if c + 1 < n:
            following = matrix[r][c + 1]
            heapq.heappush(heap, (following, r, c + 1))
    return value
