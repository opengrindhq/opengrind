def min_interval(intervals: list[list[int]], queries: list[int]) -> list[int]:
    answers = []
    for q in queries:
        best = -1
        for left, right in intervals:
            if left <= q <= right:
                size = right - left + 1
                if best == -1 or size < best:
                    best = size
        answers.append(best)
    return answers
