import heapq


def max_removal(nums: list[int], queries: list[list[int]]) -> int:
    n = len(nums)
    starts = [[] for _ in range(n)]
    for left, right in queries:
        starts[left].append(right)
    # Max-heap of right ends (stored negated) for the queries that have started and are not chosen yet.
    heap = []
    # ends[k] counts the chosen queries whose coverage stops just before index k.
    ends = [0] * (n + 1)
    active = 0
    chosen = 0
    for i in range(n):
        for right in starts[i]:
            heapq.heappush(heap, -right)
        active -= ends[i]
        need = nums[i] - active
        while need > 0:
            while heap and -heap[0] < i:
                heapq.heappop(heap)
            if not heap:
                return -1
            furthest = -heapq.heappop(heap)
            chosen += 1
            active += 1
            ends[furthest + 1] += 1
            need -= 1
    return len(queries) - chosen
