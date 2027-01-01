def category_highest_average(categories: list[str], values: list[int]) -> str:
    best = ""
    best_total, best_count = 0, 0
    for name in categories:
        total, count = 0, 0
        for j in range(len(categories)):
            if categories[j] == name:
                total += values[j]
                count += 1
        # total / count > best_total / best_count, without dividing
        mine = total * best_count
        theirs = best_total * count
        if best_count == 0 or mine > theirs:
            best, best_total, best_count = name, total, count
    return best
