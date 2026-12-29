import heapq


def min_sum_square_diff(nums1, nums2, k1, k2):
    heap = []  # each gap, negated: the largest gap comes out first
    for a, b in zip(nums1, nums2):
        gap = abs(a - b)
        heap.append(-gap)
    heapq.heapify(heap)
    moves = k1 + k2
    while moves > 0 and heap[0] < 0:
        top = -heapq.heappop(heap)
        smaller = top - 1
        heapq.heappush(heap, -smaller)
        moves -= 1
    return sum(gap * gap for gap in heap)
