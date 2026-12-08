import heapq


def k_smallest_pairs(nums1: list[int], nums2: list[int], k: int) -> list[list[int]]:
    # Wrong on purpose: a pair of values that was already taken is skipped as a repeat.
    heap = [(nums1[i] + nums2[0], i, 0) for i in range(min(len(nums1), k))]
    heapq.heapify(heap)
    seen = set()
    result = []
    while heap and len(result) < k:
        _, i, j = heapq.heappop(heap)
        pair = (nums1[i], nums2[j])
        if pair not in seen:
            seen.add(pair)
            result.append([nums1[i], nums2[j]])
        if j + 1 < len(nums2):
            heapq.heappush(heap, (nums1[i] + nums2[j + 1], i, j + 1))
    return result
