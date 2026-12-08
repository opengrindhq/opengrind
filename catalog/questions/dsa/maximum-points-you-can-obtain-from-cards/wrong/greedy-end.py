def max_score(card_points: list[int], k: int) -> int:
    # Wrong on purpose: always take the end card that is worth more.
    left, right = 0, len(card_points) - 1
    score = 0
    for _ in range(k):
        if card_points[left] >= card_points[right]:
            score += card_points[left]
            left += 1
        else:
            score += card_points[right]
            right -= 1
    return score
