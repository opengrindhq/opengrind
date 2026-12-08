def max_score(card_points: list[int], k: int) -> int:
    n = len(card_points)
    # The cards left behind form one block of this length, whatever the split.
    block = n - k
    total = sum(card_points)
    current = sum(card_points[:block])
    cheapest = current
    for right in range(block, n):
        current += card_points[right] - card_points[right - block]
        cheapest = min(cheapest, current)
    return total - cheapest
