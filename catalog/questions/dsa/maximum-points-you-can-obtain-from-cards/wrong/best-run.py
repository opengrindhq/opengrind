def max_score(card_points: list[int], k: int) -> int:
    # Wrong on purpose: treat the taken cards as one run of k cards in a row.
    current = sum(card_points[:k])
    best = current
    for i in range(k, len(card_points)):
        current += card_points[i] - card_points[i - k]
        best = max(best, current)
    return best
