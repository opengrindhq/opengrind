import heapq


def min_expected_time(probs: list[float]) -> float:
    # Wrong on purpose: the merges of an ordinary Huffman tree, then the heavier side of each merge gets the cheap letter.
    heap = [(p, i) for i, p in enumerate(probs)]
    heapq.heapify(heap)
    total = 0.0
    next_id = len(probs)
    while len(heap) > 1:
        lighter, _ = heapq.heappop(heap)
        heavier, _ = heapq.heappop(heap)
        total += heavier * 1 + lighter * 2
        heapq.heappush(heap, (lighter + heavier, next_id))
        next_id += 1
    return round(total, 5)
