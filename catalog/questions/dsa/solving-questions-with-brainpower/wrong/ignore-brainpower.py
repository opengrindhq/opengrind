def most_points(questions: list[list[int]]) -> int:
    # Wrong on purpose: solving always blocks just two questions, whatever the brainpower.
    n = len(questions)
    best = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        points, _ = questions[i]
        best[i] = max(best[i + 1], points + best[min(n, i + 2)])
    return best[0]
