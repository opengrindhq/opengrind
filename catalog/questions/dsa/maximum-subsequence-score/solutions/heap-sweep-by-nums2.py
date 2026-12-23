import heapq


def max_score(nums1: list[int], nums2: list[int], k: int) -> int:
    order = sorted(range(len(nums1)), key=lambda i: nums2[i], reverse=True)
    heap: list[int] = []
    total = 0
    best = 0
    for i in order:
        limit = nums2[i]
        value = nums1[i]
        heapq.heappush(heap, value)
        total += value
        if len(heap) > k:
            # Keep only the k largest nums1 values seen so far.
            dropped = heapq.heappop(heap)
            total -= dropped
        # Every value held has a nums2 value of at least the limit.
        score = total * limit
        if len(heap) == k:
            best = max(best, score)
    return best
