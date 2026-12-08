def repair_cars(ranks: list[int], cars: int) -> int:
    # Wrong on purpose: spreads the cars evenly over the mechanics, ignoring their ranks.
    share, extra = divmod(cars, len(ranks))
    worst = 0
    for i, rank in enumerate(ranks):
        n = share + (1 if i < extra else 0)
        worst = max(worst, rank * n * n)
    return worst
