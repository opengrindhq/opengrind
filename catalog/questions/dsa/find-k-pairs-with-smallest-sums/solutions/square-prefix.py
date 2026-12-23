import heapq


def k_smallest_pairs(nums1: list[int], nums2: list[int], k: int) -> list[list[int]]:
    best = []  # (-total, i, j): the largest sum kept sits in front
    for i in range(min(len(nums1), k)):
        sums = [nums1[i] + v for v in nums2[:k]]
        for j, total in enumerate(sums):
            heapq.heappush(best, (-total, i, j))
            if len(best) > k:
                heapq.heappop(best)
    return [[nums1[i], nums2[j]] for _, i, j in best]
