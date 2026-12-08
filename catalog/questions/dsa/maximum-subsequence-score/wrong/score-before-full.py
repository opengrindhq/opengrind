import heapq


def max_score(nums1: list[int], nums2: list[int], k: int) -> int:
    # Wrong on purpose: the sweep is right, but it also scores while fewer than k values are held.
    order = sorted(range(len(nums1)), key=lambda i: nums2[i], reverse=True)
    heap: list[int] = []
    total = 0
    best = 0
    for i in order:
        heapq.heappush(heap, nums1[i])
        total += nums1[i]
        if len(heap) > k:
            total -= heapq.heappop(heap)
        best = max(best, total * nums2[i])
    return best
