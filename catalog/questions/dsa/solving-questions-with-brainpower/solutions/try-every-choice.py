def most_points(questions: list[list[int]]) -> int:
    n = len(questions)

    def best_from(i: int) -> int:
        if i >= n:
            return 0
        points, brainpower = questions[i]
        skip = best_from(i + 1)
        solve = points + best_from(i + brainpower + 1)
        return max(skip, solve)

    return best_from(0)
