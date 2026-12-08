def category_highest_average(categories: list[str], values: list[int]) -> str:
    totals = {}
    for cat, v in zip(categories, values):
        s, c = totals.get(cat, (0, 0))
        totals[cat] = (s + v, c + 1)
    best = None
    best_sum, best_count = 0, 1
    for cat, (s, c) in totals.items():
        if best is None or s * best_count > best_sum * c:
            best, best_sum, best_count = cat, s, c
    return best
