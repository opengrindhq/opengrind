import heapq


def sort_nearly_sorted(arr: list[int], k: int) -> list[int]:
    # Wrong on purpose: the window holds k values, one short of the k + 1 that can be needed.
    heap = arr[:k]
    heapq.heapify(heap)
    out = []
    for i in range(k, len(arr)):
        smallest = heapq.heappop(heap)
        out.append(smallest)
        heapq.heappush(heap, arr[i])
    while heap:
        smallest = heapq.heappop(heap)
        out.append(smallest)
    return out
