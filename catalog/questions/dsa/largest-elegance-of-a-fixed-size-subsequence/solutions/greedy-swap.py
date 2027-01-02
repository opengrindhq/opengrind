def find_maximum_elegance(items: list[list[int]], k: int) -> int:
    ordered = sorted(items, key=lambda it: -it[0])
    seen = set()
    # Profits of taken items whose category was already covered. The smallest is last.
    dups = []
    total = 0
    for profit, cat in ordered[:k]:
        total += profit
        if cat in seen:
            dups.append(profit)
        else:
            seen.add(cat)
    top_k = total + len(seen) ** 2
    best = top_k
    for profit, cat in ordered[k:]:
        if not dups:
            break
        if cat in seen:
            continue
        # Swap the smallest repeat for an item that brings a new category.
        seen.add(cat)
        given_up = dups.pop()
        total += profit - given_up
        elegance = total + len(seen) ** 2
        best = max(best, elegance)
    return best
