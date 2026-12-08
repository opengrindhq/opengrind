def find_right_interval(intervals):
    # Wrong on purpose: takes the first far-enough interval in the input, not the one with the smallest start.
    answer = []
    for _, end in intervals:
        found = -1
        for j, (start, _) in enumerate(intervals):
            if start >= end:
                found = j
                break
        answer.append(found)
    return answer
