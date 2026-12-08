def max_rating_sum(ratings: list[int]) -> int:
    # Wrong on purpose: take every positive rating and skip every negative one, ignoring the pair rule.
    return sum(r for r in ratings if r > 0)
