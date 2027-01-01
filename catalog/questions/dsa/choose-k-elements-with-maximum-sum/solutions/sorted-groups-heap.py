import heapq


def find_max_sum(nums1: list[int], nums2: list[int], k: int) -> list[int]:
    n = len(nums1)
    order = sorted(range(n), key=lambda i: nums1[i])
    answer = [0] * n
    heap = []  # the k largest nums2 values seen so far, smallest on top
    total = 0
    pos = 0
    while pos < n:
        limit = nums1[order[pos]]
        end = pos
        while end < n and nums1[order[end]] == limit:
            end += 1
        group = order[pos:end]
        # A group reads the total before adding its own values, since equal nums1 values are not smaller.
        for i in group:
            answer[i] = total
        for i in group:
            value = nums2[i]
            heapq.heappush(heap, value)
            total += value
            if len(heap) > k:
                dropped = heapq.heappop(heap)
                total -= dropped
        pos = end
    return answer
