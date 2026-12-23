import heapq


def sort_nearly_sorted(arr: list[int], k: int) -> list[int]:
    heap = arr[:k + 1]  # every value that could belong in slot 0
    heapq.heapify(heap)
    out = []
    for i in range(k + 1, len(arr)):
        # arr[i] and everything after it is more than k places from the slot being filled.
        smallest = heapq.heappop(heap)
        out.append(smallest)
        heapq.heappush(heap, arr[i])  # now the next slot's candidates are all in
    while heap:
        smallest = heapq.heappop(heap)
        out.append(smallest)
    return out
