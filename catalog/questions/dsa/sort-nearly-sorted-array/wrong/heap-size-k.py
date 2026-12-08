import heapq


def sort_nearly_sorted(arr: list[int], k: int) -> list[int]:
    # Wrong on purpose: the window holds k values, one short of the k + 1 that can be needed.
    heap = arr[:k]
    heapq.heapify(heap)
    out = []
    for x in arr[k:]:
        out.append(heapq.heappop(heap))
        heapq.heappush(heap, x)
    while heap:
        out.append(heapq.heappop(heap))
    return out
