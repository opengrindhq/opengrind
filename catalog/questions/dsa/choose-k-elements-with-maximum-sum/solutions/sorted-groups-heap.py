import heapq


def find_max_sum(nums1: list[int], nums2: list[int], k: int) -> list[int]:
    n = len(nums1)
    order = sorted(range(n), key=lambda i: nums1[i])
    answer = [0] * n
    heap = []  # the k largest nums2 values seen so far, smallest on top
    total = 0
    pos = 0
    while pos < n:
        end = pos
        while end < n and nums1[order[end]] == nums1[order[pos]]:
            end += 1
        # A group reads the total before adding its own values, since equal nums1 values are not smaller.
        for idx in order[pos:end]:
            answer[idx] = total
        for idx in order[pos:end]:
            heapq.heappush(heap, nums2[idx])
            total += nums2[idx]
            if len(heap) > k:
                total -= heapq.heappop(heap)
        pos = end
    return answer
