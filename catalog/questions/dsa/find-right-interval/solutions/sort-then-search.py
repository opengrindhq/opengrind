from bisect import bisect_left


def find_right_interval(intervals):
    # Sort the starts once, remembering which interval each one came from.
    order = sorted(range(len(intervals)), key=lambda i: intervals[i][0])
    starts = [intervals[i][0] for i in order]
    answer = []
    for _, end in intervals:
        pos = bisect_left(starts, end)
        answer.append(order[pos] if pos < len(starts) else -1)
    return answer
