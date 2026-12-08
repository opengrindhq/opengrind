def minimum_card_pickup(cards: list[int]) -> int:
    best = -1
    n = len(cards)
    for i in range(n):
        # From each starting card, extend the run until it holds a matching pair.
        seen = set()
        for j in range(i, n):
            if cards[j] in seen:
                run = j - i + 1
                if best == -1 or run < best:
                    best = run
                break
            seen.add(cards[j])
    return best
