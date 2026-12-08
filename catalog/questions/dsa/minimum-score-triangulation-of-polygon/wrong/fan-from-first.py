def min_score_triangulation(values: list[int]) -> int:
    # Wrong on purpose: fans every triangle out of corner 0, one cutting only.
    return sum(values[0] * values[k] * values[k + 1] for k in range(1, len(values) - 1))
