def max_score(card_points: list[int], k: int) -> int:
    n = len(card_points)
    best = 0
    for left_count in range(k + 1):
        right_count = k - left_count
        first_right = n - right_count  # the first card taken from the right side
        score = 0
        for i in range(left_count):
            score += card_points[i]
        for i in range(right_count):
            score += card_points[first_right + i]
        best = max(best, score)
    return best
