import heapq


def k_smallest_pairs(nums1: list[int], nums2: list[int], k: int) -> list[list[int]]:
    # Each row i pairs nums1[i] with nums2 in order, so its sums never fall. Only the front of each row competes.
    firsts = [u + nums2[0] for u in nums1[:k]]
    heap = [(total, i, 0) for i, total in enumerate(firsts)]
    heapq.heapify(heap)
    result = []
    while heap and len(result) < k:
        total, i, j = heapq.heappop(heap)
        result.append([nums1[i], nums2[j]])
        if j + 1 < len(nums2):
            following = nums1[i] + nums2[j + 1]
            heapq.heappush(heap, (following, i, j + 1))
    return result
