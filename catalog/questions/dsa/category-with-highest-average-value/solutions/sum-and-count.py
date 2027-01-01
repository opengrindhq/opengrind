def category_highest_average(categories: list[str], values: list[int]) -> str:
    totals: dict[str, tuple[int, int]] = {}  # category -> (total, number of rows)
    for i, name in enumerate(categories):
        old_total, old_count = totals.get(name, (0, 0))
        total = old_total + values[i]
        count = old_count + 1
        totals[name] = (total, count)
    names = list(totals)  # in order of first appearance
    best = names[0]
    best_total, best_count = totals[best]
    for rival in names[1:]:
        rival_total, rival_count = totals[rival]
        # rival_total / rival_count > best_total / best_count, without dividing
        rival_scaled = rival_total * best_count
        best_scaled = best_total * rival_count
        if rival_scaled > best_scaled:
            best, best_total, best_count = rival, rival_total, rival_count
    return best
