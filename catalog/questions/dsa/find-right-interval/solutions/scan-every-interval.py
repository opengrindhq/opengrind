def find_right_interval(intervals):
    answer = []
    for i, (_, end) in enumerate(intervals):
        best = -1  # the far-enough interval with the smallest start so far
        for j, (start, _) in enumerate(intervals):
            if start >= end and (best == -1 or start < intervals[best][0]):
                best = j
        answer.append(best)
    return answer
