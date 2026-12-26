import bisect


def leftmost_building_queries(heights: list[int], queries: list[list[int]]) -> list[int]:
    n = len(heights)
    answers = [-1] * len(queries)
    waiting = [[] for _ in range(n)]  # queries whose later building is i and that need a taller building after it
    for qi, (a, b) in enumerate(queries):
        if a > b:
            a, b = b, a
        if a == b or heights[a] < heights[b]:
            answers[qi] = b
        else:
            waiting[b].append((qi, heights[a]))
    # Records of the sweep: buildings taller than everything between them and the sweep position.
    # Negated heights increase from bottom to top, so a search finds the first record taller than a bar.
    neg_heights = []
    record_index = []
    for i in range(n - 1, -1, -1):
        for qi, bar in waiting[i]:
            p = bisect.bisect_left(neg_heights, -bar)
            nearest = record_index[p - 1] if p > 0 else -1
            answers[qi] = nearest
        while neg_heights and -neg_heights[-1] <= heights[i]:
            neg_heights.pop()
            record_index.pop()
        neg_heights.append(-heights[i])
        record_index.append(i)
    return answers
