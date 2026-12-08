import heapq


def max_kelements(nums, k):
    # Python's heapq is a min-heap, so the values are stored negated to keep the largest on top.
    heap = [-x for x in nums]
    heapq.heapify(heap)
    score = 0
    for _ in range(k):
        top = -heapq.heappop(heap)
        score += top
        heapq.heappush(heap, -((top + 2) // 3))
    return score
