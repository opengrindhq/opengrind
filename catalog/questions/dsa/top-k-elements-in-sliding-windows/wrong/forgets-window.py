import heapq


def top_in_windows(nums: list[int], size: int, top: int) -> list[list[int]]:
    # Wrong on purpose: values that have slid off the left side are never removed from the heap.
    heap = []
    result = []
    for i, value in enumerate(nums):
        heapq.heappush(heap, (-value, i))
        if i < size - 1:
            continue
        picked = []
        while len(picked) < top:
            picked.append(heapq.heappop(heap))
        for item in picked:
            heapq.heappush(heap, item)
        result.append([-neg for neg, _ in picked])
    return result
