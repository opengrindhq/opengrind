import heapq


def k_sum(nums: list[int], k: int) -> int:
    total = sum(x for x in nums if x > 0)
    values = sorted(abs(x) for x in nums)
    n = len(values)
    # Each heap entry is (drop, index of the largest value in the drop); the empty drop comes first.
    heap = [(0, -1)]
    drop = 0
    for _ in range(k):
        drop, i = heapq.heappop(heap)
        if i + 1 < n:
            heapq.heappush(heap, (drop + values[i + 1], i + 1))
            if i >= 0:
                heapq.heappush(heap, (drop - values[i] + values[i + 1], i + 1))
    return total - drop
