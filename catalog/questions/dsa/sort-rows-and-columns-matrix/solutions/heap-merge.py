import heapq


def sort_matrix(mat: list[list[int]]) -> list[int]:
    n = len(mat)
    # The front of a row is its first value not taken yet. Only the fronts are kept.
    heap = [(mat[r][0], r, 0) for r in range(n)]
    heapq.heapify(heap)
    result = []
    while heap:
        value, r, c = heapq.heappop(heap)
        result.append(value)
        if c + 1 < n:
            following = mat[r][c + 1]
            heapq.heappush(heap, (following, r, c + 1))
    return result
