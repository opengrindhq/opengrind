def max_rating_sum(ratings: list[int]) -> int:
    NEG = -10**12
    taken, skipped = 0, NEG
    for r in ratings:
        taken, skipped = max(taken, skipped) + r, taken
    return max(taken, skipped)
