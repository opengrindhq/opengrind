def most_points(questions: list[list[int]]) -> int:
    # Wrong on purpose: solve a question unless the next one has more points.
    n = len(questions)
    i = 0
    total = 0
    while i < n:
        points, brainpower = questions[i]
        if i + 1 < n and points < questions[i + 1][0]:
            i += 1
        else:
            total += points
            i += brainpower + 1
    return total
