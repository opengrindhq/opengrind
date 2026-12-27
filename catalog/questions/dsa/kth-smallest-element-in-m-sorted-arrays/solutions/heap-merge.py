import heapq


def kth_smallest(arrays: list[list[int]], k: int) -> int:
    # The front of an array is its first value not taken yet: (value, array, position).
    heap = [(arr[0], i, 0) for i, arr in enumerate(arrays)]
    heapq.heapify(heap)
    value = None
    for _ in range(k):
        value, i, j = heapq.heappop(heap)
        if j + 1 < len(arrays[i]):
            following = arrays[i][j + 1]
            heapq.heappush(heap, (following, i, j + 1))
    return value
