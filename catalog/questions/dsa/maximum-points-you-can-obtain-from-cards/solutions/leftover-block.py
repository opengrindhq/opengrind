def max_score(card_points: list[int], k: int) -> int:
    n = len(card_points)
    # The cards left behind form one block of this length, whatever the split.
    block = n - k
    total = sum(card_points)
    current = sum(card_points[i] for i in range(block))
    cheapest = current
    for right in range(block, n):
        # The block slides one card on, to cover start..right.
        start = right - block + 1
        entering = card_points[right]
        leaving = card_points[start - 1]
        current += entering - leaving
        cheapest = min(cheapest, current)
    return total - cheapest
