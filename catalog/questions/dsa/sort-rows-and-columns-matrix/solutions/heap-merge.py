import heapq


def sort_matrix(mat: list[list[int]]) -> list[int]:
    n = len(mat)
    heap = [(mat[r][0], r, 0) for r in range(n)]
    heapq.heapify(heap)
    result = []
    while heap:
        value, r, c = heapq.heappop(heap)
        result.append(value)
        if c + 1 < n:
            heapq.heappush(heap, (mat[r][c + 1], r, c + 1))
    return result
