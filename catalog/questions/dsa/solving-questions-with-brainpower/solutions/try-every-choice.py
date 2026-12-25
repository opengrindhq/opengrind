def most_points(questions: list[list[int]]) -> int:
    n = len(questions)

    # The most points that can still be earned from question i onward.
    def best_from(i: int) -> int:
        if i >= n:
            return 0
        points, brainpower = questions[i]
        skip = best_from(i + 1)
        # Solving question i blocks the next brainpower questions, so land is the first one still open.
        land = i + brainpower + 1
        rest = best_from(land)
        solve = points + rest
        best = max(skip, solve)
        return best

    return best_from(0)
