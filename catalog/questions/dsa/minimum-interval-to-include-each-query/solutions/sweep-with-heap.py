import heapq


def min_interval(intervals: list[list[int]], queries: list[int]) -> list[int]:
    by_start = sorted(intervals)
    order = sorted(range(len(queries)), key=lambda i: queries[i])
    open_heap = []  # (size, right) of the intervals that have started by the current query
    answers = [-1] * len(queries)
    p = 0
    for i in order:
        q = queries[i]
        while p < len(by_start) and by_start[p][0] <= q:
            left, right = by_start[p]
            size = right - left + 1
            heapq.heappush(open_heap, (size, right))
            p += 1
        # An interval that ended before q cannot contain any later query, so drop it.
        while open_heap and open_heap[0][1] < q:
            expired = heapq.heappop(open_heap)
        if open_heap:
            answers[i] = smallest = open_heap[0][0]
    return answers
