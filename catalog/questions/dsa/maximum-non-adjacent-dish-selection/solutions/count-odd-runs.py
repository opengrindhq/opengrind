def best_dish_type(dishes: list[int]) -> int:
    counts: dict[int, int] = {}
    run = 0
    for i, dish in enumerate(dishes):
        # A dish continues a run when it matches its left neighbour.
        run = run + 1 if i > 0 and dishes[i - 1] == dish else 1
        # In each run, the 1st, 3rd, 5th... dish can be picked.
        if run % 2 == 1:
            counts[dish] = counts.get(dish, 0) + 1
    return max(counts, key=lambda d: (counts[d], -d))
