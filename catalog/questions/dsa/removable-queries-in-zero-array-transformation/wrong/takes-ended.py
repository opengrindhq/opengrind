import heapq


def max_removal(nums, queries):
    # Wrong on purpose: it takes the furthest query without checking that the query still covers index i.
    n = len(nums)
    starts = [[] for _ in range(n)]
    for left, right in queries:
        starts[left].append(right)
    heap = []
    ends = [0] * (n + 1)
    active = 0
    chosen = 0
    for i in range(n):
        for right in starts[i]:
            heapq.heappush(heap, -right)
        active -= ends[i]
        need = nums[i] - active
        while need > 0:
            if not heap:
                return -1
            furthest = -heapq.heappop(heap)
            chosen += 1
            active += 1
            ends[furthest + 1] += 1
            need -= 1
    return len(queries) - chosen
