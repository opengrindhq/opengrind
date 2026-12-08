import heapq


def kth_smallest(arrays: list[list[int]], k: int) -> int:
    heap = [(arr[0], i, 0) for i, arr in enumerate(arrays)]
    heapq.heapify(heap)
    value = None
    for _ in range(k):
        value, i, j = heapq.heappop(heap)
        if j + 1 < len(arrays[i]):
            heapq.heappush(heap, (arrays[i][j + 1], i, j + 1))
    return value
