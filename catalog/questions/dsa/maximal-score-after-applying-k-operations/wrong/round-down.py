import heapq


def max_kelements(nums, k):
    # Wrong on purpose: shrinks each used value by rounding down instead of up.
    heap = [-x for x in nums]
    heapq.heapify(heap)
    score = 0
    for _ in range(k):
        top = -heapq.heappop(heap)
        score += top
        heapq.heappush(heap, -(top // 3))
    return score
