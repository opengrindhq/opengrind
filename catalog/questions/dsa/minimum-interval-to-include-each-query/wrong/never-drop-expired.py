import heapq


def min_interval(intervals: list[list[int]], queries: list[int]) -> list[int]:
    # Wrong on purpose: intervals that ended before the query are never removed from the heap.
    by_start = sorted(intervals)
    order = sorted(range(len(queries)), key=lambda i: queries[i])
    heap = []
    answers = [-1] * len(queries)
    p = 0
    for i in order:
        q = queries[i]
        while p < len(by_start) and by_start[p][0] <= q:
            left, right = by_start[p]
            heapq.heappush(heap, (right - left + 1, right))
            p += 1
        if heap:
            answers[i] = heap[0][0]
    return answers
