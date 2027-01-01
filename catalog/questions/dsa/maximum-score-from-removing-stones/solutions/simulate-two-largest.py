def maximum_score(a: int, b: int, c: int) -> int:
    piles = [a, b, c]
    score = 0
    while True:
        # The pile with the most stones left.
        top = 0
        for pile in range(1, 3):
            if piles[pile] > piles[top]:
                top = pile
        # The larger of the other two piles.
        other = 1 if top == 0 else 0
        for pile in range(3):
            if pile != top and piles[pile] > piles[other]:
                other = pile
        # Fewer than two piles still have stones.
        if piles[other] <= 0:
            break
        piles[top] -= 1
        piles[other] -= 1
        score += 1
    return score
