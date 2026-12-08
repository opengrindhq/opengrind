def most_points(questions: list[list[int]]) -> int:
    n = len(questions)
    # best[i] is the most points that can still be earned from question i onward.
    best = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        points, brainpower = questions[i]
        skip = best[i + 1]
        solve = points + best[min(n, i + brainpower + 1)]
        best[i] = max(skip, solve)
    return best[0]
