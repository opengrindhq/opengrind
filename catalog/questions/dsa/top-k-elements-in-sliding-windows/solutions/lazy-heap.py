import heapq


def top_in_windows(nums: list[int], size: int, top: int) -> list[list[int]]:
    heap = []  # (negated value, position), so the largest value comes out first
    result = []
    for i, value in enumerate(nums):
        heapq.heappush(heap, (-value, i))
        start = i - size + 1  # the window is start..i
        if start < 0:
            continue
        picked = []  # positions of this window's largest values, largest first
        while len(picked) < top:
            while heap[0][1] < start:
                stale = heapq.heappop(heap)[1]  # left of the window, so never needed again
            picked.append(heapq.heappop(heap)[1])
        for pos in picked:
            heapq.heappush(heap, (-nums[pos], pos))  # the next window may need it too
        result.append([nums[pos] for pos in picked])
    return result
