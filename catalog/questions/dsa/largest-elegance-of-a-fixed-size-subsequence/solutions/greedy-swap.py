def find_maximum_elegance(items: list[list[int]], k: int) -> int:
    ordered = sorted(items, key=lambda it: -it[0])
    seen = set()
    # Profits of chosen items whose category is already taken, most profitable first.
    dups = []
    total = 0
    for profit, cat in ordered[:k]:
        total += profit
        if cat in seen:
            dups.append(profit)
        else:
            seen.add(cat)
    best = total + len(seen) ** 2
    for profit, cat in ordered[k:]:
        if not dups:
            break
        if cat in seen:
            continue
        # Trade the least profitable repeat for an item that opens a new category.
        seen.add(cat)
        total += profit - dups.pop()
        best = max(best, total + len(seen) ** 2)
    return best
