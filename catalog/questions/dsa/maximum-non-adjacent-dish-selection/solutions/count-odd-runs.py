def best_dish_type(dishes: list[int]) -> int:
    counts: dict[int, int] = {}
    run = 0
    for i, dish in enumerate(dishes):
        # A dish continues a run when it matches its left neighbour.
        run = run + 1 if i > 0 and dishes[i - 1] == dish else 1
        # In each run, the 1st, 3rd, 5th... dish can be picked.
        if run % 2 == 1:
            counts[dish] = counts.get(dish, 0) + 1

    best, best_count = -1, -1
    for kind, count in counts.items():
        # More picks win. On a tie, the smaller type wins.
        if count > best_count or (count == best_count and kind < best):
            best, best_count = kind, count
    return best
