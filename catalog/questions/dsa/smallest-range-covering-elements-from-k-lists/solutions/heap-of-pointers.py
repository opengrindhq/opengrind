import heapq


def smallest_range(nums: list[list[int]]) -> list[int]:
    # One pointer per list. The heap holds (value, list index, position) for each pointer, smallest on top.
    heap = [(row[0], i, 0) for i, row in enumerate(nums)]
    heapq.heapify(heap)
    high = max(row[0] for row in nums)
    best = None
    while True:
        low, i, j = heap[0]
        width = high - low
        if best is None or (width, low) < (best[0], best[1]):
            best = (width, low, high)
        if j + 1 == len(nums[i]):
            return [best[1], best[2]]
        nxt = nums[i][j + 1]
        high = max(high, nxt)
        heapq.heapreplace(heap, (nxt, i, j + 1))
