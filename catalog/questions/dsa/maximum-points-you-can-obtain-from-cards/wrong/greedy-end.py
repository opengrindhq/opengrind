def max_score(card_points: list[int], k: int) -> int:
    # Wrong on purpose: always take the end card that is worth more.
    left, right = 0, len(card_points) - 1
    score = 0
    for _ in range(k):
        left_card, right_card = card_points[left], card_points[right]
        if left_card >= right_card:
            score += left_card
            left += 1
        else:
            score += right_card
            right -= 1
    return score
