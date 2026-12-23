import heapq


def max_sliding_window(nums, k):
    heap = []  # (negated value, position), so the largest value is on top
    result = []
    for i, value in enumerate(nums):
        start = max(0, i - k + 1)  # the window is start..i
        heapq.heappush(heap, (-value, i))
        if i >= k - 1:
            while heap[0][1] < start:
                stale = heapq.heappop(heap)[1]  # it has left the window
            top = heap[0][1]
            result.append(nums[top])
    return result
