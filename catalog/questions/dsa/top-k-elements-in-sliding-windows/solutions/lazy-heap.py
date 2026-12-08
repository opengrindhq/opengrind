import heapq


def top_in_windows(nums: list[int], size: int, top: int) -> list[list[int]]:
    heap = []
    result = []
    for i, value in enumerate(nums):
        heapq.heappush(heap, (-value, i))
        start = i - size + 1
        if start < 0:
            continue
        picked = []
        while len(picked) < top:
            item = heapq.heappop(heap)
            if item[1] < start:
                continue
            picked.append(item)
        for item in picked:
            heapq.heappush(heap, item)
        result.append([-neg for neg, _ in picked])
    return result
