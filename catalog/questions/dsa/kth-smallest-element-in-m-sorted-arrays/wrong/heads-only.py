import heapq


def kth_smallest(arrays: list[list[int]], k: int) -> int:
    # Wrong on purpose: pops only the front values and never refills from the array just used.
    heap = [(arr[0], i) for i, arr in enumerate(arrays)]
    heapq.heapify(heap)
    value = None
    for _ in range(min(k, len(heap))):
        value, _ = heapq.heappop(heap)
    return value
