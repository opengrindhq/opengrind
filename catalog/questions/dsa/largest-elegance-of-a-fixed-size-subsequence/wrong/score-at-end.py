def find_maximum_elegance(items: list[list[int]], k: int) -> int:
    # Wrong on purpose: the elegance is only worked out after every swap has been made.
    ordered = sorted(items, key=lambda it: -it[0])
    seen = set()
    dups = []
    total = 0
    for profit, cat in ordered[:k]:
        total += profit
        if cat in seen:
            dups.append(profit)
        else:
            seen.add(cat)
    for profit, cat in ordered[k:]:
        if not dups:
            break
        if cat in seen:
            continue
        seen.add(cat)
        given_up = dups.pop()
        total += profit - given_up
    return total + len(seen) ** 2
