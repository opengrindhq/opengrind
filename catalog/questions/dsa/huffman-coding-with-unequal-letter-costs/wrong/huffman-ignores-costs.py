import heapq


def min_expected_time(probs: list[float]) -> float:
    # Wrong on purpose: an ordinary Huffman tree, pricing the left branch at 1 and the right at 2.
    heap = [(p, i) for i, p in enumerate(probs)]
    heapq.heapify(heap)
    total = 0.0
    next_id = len(probs)
    while len(heap) > 1:
        p1, _ = heapq.heappop(heap)
        p2, _ = heapq.heappop(heap)
        total += p1 * 1 + p2 * 2
        heapq.heappush(heap, (p1 + p2, next_id))
        next_id += 1
    return round(total, 5)
