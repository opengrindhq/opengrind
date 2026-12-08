import heapq


def find_max_sum(nums1: list[int], nums2: list[int], k: int) -> list[int]:
    # Wrong on purpose: positions with equal nums1 values are not grouped, so a later tie sees an earlier one.
    n = len(nums1)
    order = sorted(range(n), key=lambda i: nums1[i])
    answer = [0] * n
    heap = []
    total = 0
    for idx in order:
        answer[idx] = total
        heapq.heappush(heap, nums2[idx])
        total += nums2[idx]
        if len(heap) > k:
            total -= heapq.heappop(heap)
    return answer
