import heapq


def sort_nearly_sorted(arr: list[int], k: int) -> list[int]:
    heap = arr[:k + 1]
    heapq.heapify(heap)
    out = []
    # The next output is always inside the window, since every value is at most k places away.
    for x in arr[k + 1:]:
        out.append(heapq.heappop(heap))
        heapq.heappush(heap, x)
    while heap:
        out.append(heapq.heappop(heap))
    return out
