import heapq


def pick_gifts(gifts: list[int], k: int) -> int:
    heap = list(gifts)
    heapq.heapify_max(heap)  # a max-heap: heap[0] is always the biggest pile
    for second in range(k):
        before = heap[0]
        after = int(before ** 0.5)
        heapq.heapreplace_max(heap, after)  # take the front pile out and put the shrunk one in
    total = sum(heap)
    return total
