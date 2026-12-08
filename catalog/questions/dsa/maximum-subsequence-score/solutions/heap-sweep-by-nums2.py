import heapq


def max_score(nums1: list[int], nums2: list[int], k: int) -> int:
    order = sorted(range(len(nums1)), key=lambda i: nums2[i], reverse=True)
    heap: list[int] = []
    total = 0
    best = 0
    for i in order:
        heapq.heappush(heap, nums1[i])
        total += nums1[i]
        if len(heap) > k:
            # Keep only the k largest nums1 values seen so far.
            total -= heapq.heappop(heap)
        if len(heap) == k:
            # nums2[i] is the smallest nums2 value in play, so it limits the score.
            best = max(best, total * nums2[i])
    return best
