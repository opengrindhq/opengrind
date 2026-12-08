def maximum_score(a: int, b: int, c: int) -> int:
    piles = sorted([a, b, c])
    score = 0
    while piles[1] > 0:
        piles[1] -= 1
        piles[2] -= 1
        score += 1
        piles.sort()
    return score
