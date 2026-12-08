from bisect import bisect_right


def find_right_interval(intervals):
    # Wrong on purpose: needs a start strictly after the end, so a start equal to the end never matches.
    order = sorted(range(len(intervals)), key=lambda i: intervals[i][0])
    starts = [intervals[i][0] for i in order]
    answer = []
    for _, end in intervals:
        pos = bisect_right(starts, end)
        answer.append(order[pos] if pos < len(starts) else -1)
    return answer
