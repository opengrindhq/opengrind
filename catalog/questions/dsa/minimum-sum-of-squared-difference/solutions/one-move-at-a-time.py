import heapq


def min_sum_square_diff(nums1, nums2, k1, k2):
    heap = [-abs(a - b) for a, b in zip(nums1, nums2)]  # negated: the largest gap comes out first
    heapq.heapify(heap)
    moves = k1 + k2
    while moves > 0 and heap and heap[0] < 0:
        top = -heapq.heappop(heap)
        heapq.heappush(heap, -(top - 1))
        moves -= 1
    return sum(x * x for x in heap)
