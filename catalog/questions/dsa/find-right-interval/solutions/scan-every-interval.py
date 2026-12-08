def find_right_interval(intervals):
    answer = []
    for _, end_i in intervals:
        best = -1
        for j, (start_j, _) in enumerate(intervals):
            if start_j >= end_i and (best == -1 or start_j < intervals[best][0]):
                best = j
        answer.append(best)
    return answer
