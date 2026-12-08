def category_highest_average(categories: list[str], values: list[int]) -> str:
    # Wrong on purpose: compares each category's total instead of its average.
    totals = {}
    for cat, v in zip(categories, values):
        totals[cat] = totals.get(cat, 0) + v
    return max(totals, key=lambda c: totals[c])
