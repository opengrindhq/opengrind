import heapq


def max_sliding_window(nums, k):
    heap = []  # (negated value, index), so the largest value is on top
    result = []
    for i, value in enumerate(nums):
        heapq.heappush(heap, (-value, i))
        if i >= k - 1:
            while heap[0][1] <= i - k:
                heapq.heappop(heap)
            result.append(-heap[0][0])
    return result
